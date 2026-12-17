#define _CRT_SECURE_NO_WARNINGS
#include <windows.h>
#include <stdio.h>
#include <wchar.h>
#include <time.h>

#pragma comment(lib, "advapi32.lib")

#define SERVICE_NAME      L"WpfAppMonitorService"
#define LOG_FILE_NAME     L"WpfMonitorLog.txt"
#define CHECK_INTERVAL_MS 3000

SERVICE_STATUS g_ServiceStatus = { 0 };
SERVICE_STATUS_HANDLE g_StatusHandle = NULL;
HANDLE g_ServiceStopEvent = NULL;

wchar_t g_LogFilePath[MAX_PATH] = { 0 };
int counter = 0;

// Определение пути к файлу логов
void InitLogPath() {
    GetModuleFileNameW(NULL, g_LogFilePath, MAX_PATH);

    wchar_t* lastSlash = wcsrchr(g_LogFilePath, L'\\');

    if (lastSlash != NULL) {
        *(lastSlash + 1) = L'\0';
    }

    wcscat(g_LogFilePath, LOG_FILE_NAME);
}

// Запись сообщения в файл
void WriteLog(const wchar_t* message) {
    FILE* file = _wfopen(g_LogFilePath, L"a, ccs=UTF-8");

    if (file != NULL) {
        time_t rawTime = time(NULL);
        struct tm* timeInfo = localtime(&rawTime);
        wchar_t timeBuffer[32];

        wcsftime(timeBuffer, 32,
            L"%Y-%m-%d %H:%M:%S", timeInfo);

        fwprintf(file, L"[%ls] %ls\n", timeBuffer, message);

        fclose(file);
    }
}

// Обработка команды остановки службы
VOID WINAPI ServiceCtrlHandler(DWORD CtrlCode) {
    if (CtrlCode == SERVICE_CONTROL_STOP &&
        g_ServiceStatus.dwCurrentState == SERVICE_RUNNING) {

        g_ServiceStatus.dwControlsAccepted = 0;
        g_ServiceStatus.dwCurrentState = SERVICE_STOP_PENDING;

        SetServiceStatus(g_StatusHandle, &g_ServiceStatus);
        SetEvent(g_ServiceStopEvent);
    }
}

// Основной рабочий поток
DWORD WINAPI ServiceWorkerThread(LPVOID lpParam) {
    WriteLog(L"Служба запущена.");

    counter = 0;

    while (WaitForSingleObject(
        g_ServiceStopEvent,
        CHECK_INTERVAL_MS) == WAIT_TIMEOUT) {

        counter++;

        wchar_t message[128];

        swprintf_s(message, 128,
            L"Значение счетчика: %d", counter);

        WriteLog(message);
    }

    WriteLog(L"Служба остановлена.");

    return ERROR_SUCCESS;
}

// Основная функция службы
VOID WINAPI ServiceMain(DWORD argc, LPWSTR* argv) {
    InitLogPath();

    g_StatusHandle = RegisterServiceCtrlHandlerW(
        SERVICE_NAME, ServiceCtrlHandler);

    if (!g_StatusHandle)
        return;

    g_ServiceStatus.dwServiceType = SERVICE_WIN32_OWN_PROCESS;
    g_ServiceStatus.dwCurrentState = SERVICE_START_PENDING;

    SetServiceStatus(g_StatusHandle, &g_ServiceStatus);

    g_ServiceStopEvent = CreateEvent(NULL, TRUE, FALSE, NULL);

    if (!g_ServiceStopEvent) {
        g_ServiceStatus.dwCurrentState = SERVICE_STOPPED;
        g_ServiceStatus.dwWin32ExitCode = GetLastError();

        SetServiceStatus(g_StatusHandle, &g_ServiceStatus);
        return;
    }

    g_ServiceStatus.dwControlsAccepted = SERVICE_ACCEPT_STOP;
    g_ServiceStatus.dwCurrentState = SERVICE_RUNNING;

    SetServiceStatus(g_StatusHandle, &g_ServiceStatus);

    HANDLE hThread = CreateThread(
        NULL, 0, ServiceWorkerThread, NULL, 0, NULL);

    if (hThread != NULL) {
        WaitForSingleObject(hThread, INFINITE);
        CloseHandle(hThread);
    }
    else {
        g_ServiceStatus.dwWin32ExitCode = GetLastError();
    }

    CloseHandle(g_ServiceStopEvent);

    g_ServiceStatus.dwControlsAccepted = 0;
    g_ServiceStatus.dwCurrentState = SERVICE_STOPPED;

    SetServiceStatus(g_StatusHandle, &g_ServiceStatus);
}

// Точка входа
int wmain(int argc, wchar_t* argv[]) {
    SERVICE_TABLE_ENTRYW ServiceTable[] = {
        { (LPWSTR)SERVICE_NAME, ServiceMain },
        { NULL, NULL }
    };

    if (!StartServiceCtrlDispatcherW(ServiceTable)) {
        return GetLastError();
    }

    return 0;
}