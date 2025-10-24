import { app, BrowserWindow, dialog } from "electron";
import { spawn, ChildProcess } from "child_process";
import path from "path";
import { fileURLToPath } from "url";
import { promises as fs } from "fs";

// ==========================================
// CONFIGURATION & GLOBALS
// ==========================================

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

const SERVER_PORT = 4000;
let serverProcess: ChildProcess | null = null;
let splashWindow: BrowserWindow | null = null;
let mainWindow: BrowserWindow | null = null;

// ==========================================
// UTILITY FUNCTIONS
// ==========================================

const log = (message: string) => {
    console.log(`${new Date().toISOString()} - ${message}`);
    if (app.isPackaged) {
        const logPath = path.join(app.getPath('userData'), 'app.log');
        fs.appendFile(logPath, `${new Date().toISOString()} - ${message}\n`).catch(() => { });
    }
};

const killProcessTree = async (pid: number): Promise<void> => {
    if (process.platform === 'win32') {
        return new Promise((resolve) => {
            const killCommand = spawn('taskkill', ['/pid', pid.toString(), '/t', '/f'], {
                stdio: 'pipe'
            });

            killCommand.on('exit', (code) => {
                log(`taskkill exited with code: ${code}`);
                resolve();
            });

            killCommand.on('error', (error) => {
                log(`taskkill error: ${error}`);
                resolve();
            });
        });
    } else {
        try {
            process.kill(-pid, 'SIGTERM');
            log(`Sent SIGTERM to process group -${pid}`);
        } catch (error) {
            log(`Error killing process group: ${error}`);
        }
    }
};

const killServerProcess = async (): Promise<void> => {
    if (!serverProcess) {
        log("No server process to kill");
        return;
    }

    return new Promise(async (resolve) => {
        const pid = serverProcess!.pid;
        log(`Killing server process with PID: ${pid}`);

        if (!pid) {
            log("No PID available for server process");
            serverProcess = null;
            resolve();
            return;
        }

        try {
            await killProcessTree(pid);
            log("✓ Process tree killed");
            serverProcess = null;
            resolve();
            return;
        } catch (error) {
            log(`Error killing process tree: ${error}`);
        }

        // Fallback graceful shutdown
        const forceKillTimeout = setTimeout(() => {
            if (serverProcess && !serverProcess.killed) {
                log("Graceful shutdown failed, force killing process...");
                try {
                    serverProcess!.kill('SIGKILL');
                    log("✓ Process force killed with SIGKILL");
                } catch (error) {
                    log(`Error force killing process: ${error}`);
                }
            }
            serverProcess = null;
            resolve();
        }, 2000);

        serverProcess!.on('exit', (code, signal) => {
            log(`Server process exited with code ${code} and signal ${signal}`);
            clearTimeout(forceKillTimeout);
            serverProcess = null;
            resolve();
        });

        try {
            const killed = serverProcess!.kill('SIGTERM');
            if (killed) {
                log("✓ SIGTERM sent to server process");
            } else {
                log("Process already terminated");
                clearTimeout(forceKillTimeout);
                serverProcess = null;
                resolve();
            }
        } catch (error) {
            log(`Process already terminated: ${error}`);
            clearTimeout(forceKillTimeout);
            serverProcess = null;
            resolve();
        }
    });
};

// ==========================================
// SERVER MANAGEMENT
// ==========================================

const startServer = async (): Promise<void> => {
    return new Promise(async (resolve, reject) => {
        const isDev = !app.isPackaged;

        log(`Starting server - isDev: ${isDev}, isPackaged: ${app.isPackaged}`);
        log(`Current directory: ${__dirname}`);

        try {
            if (isDev) {
                log("Starting development server...");
                serverProcess = spawn("npm", ["run", "dev"], {
                    env: {
                        ...process.env,
                        PORT: SERVER_PORT.toString(),
                    },
                    stdio: "pipe",
                    shell: true,
                    detached: false
                });
            } else {
                log("Starting production server...");
                serverProcess = spawn("npm", ["run", "start"], {
                    env: {
                        ...process.env,
                        PORT: SERVER_PORT.toString(),
                    },
                    stdio: "pipe",
                    shell: true,
                    detached: false
                });
            }

            let serverReady = false;

            serverProcess.stdout?.on("data", (data) => {
                const output = data.toString();
                log(`Server stdout: ${output}`);

                if ((output.includes("Ready") ||
                    output.includes("started") ||
                    output.includes("Local:") ||
                    output.includes("localhost")) && !serverReady) {
                    serverReady = true;
                    log("✓ Server is ready!");
                    resolve();
                }
            });

            serverProcess.stderr?.on("data", (data) => {
                const error = data.toString();
                log(`Server stderr: ${error}`);
            });

            serverProcess.on("error", (error) => {
                log(`Server process error: ${error}`);
                reject(error);
            });

            serverProcess.on("exit", (code, signal) => {
                log(`Server process exited with code ${code} and signal ${signal}`);
            });

            serverProcess.on("spawn", () => {
                log("Server process spawned successfully");
            });

            // Timeout fallback
            setTimeout(() => {
                if (!serverReady) {
                    log("Server startup timeout, proceeding anyway...");
                    resolve();
                }
            }, isDev ? 15000 : 8000);

        } catch (error) {
            reject(error);
        }
    });
};

// ==========================================
// WINDOW MANAGEMENT
// ==========================================

const createSplashWindow = (): void => {
    log("Creating splash screen...");

    splashWindow = new BrowserWindow({
        width: 400,
        height: 350,
        frame: false,
        alwaysOnTop: true,
        transparent: false,
        resizable: false,
        webPreferences: {
            nodeIntegration: false,
            contextIsolation: true,
        },
        show: false
    });

    const splashPath = path.join(__dirname, 'splash.html');
    splashWindow.loadFile(splashPath, {
        query: { version: app.getVersion() }
    });

    splashWindow.once('ready-to-show', () => {
        splashWindow?.show();
        log("✓ Splash screen displayed");
    });

    splashWindow.on('closed', () => {
        splashWindow = null;
    });
};

const createMainWindow = async (): Promise<void> => {
    log("Creating main window...");

    mainWindow = new BrowserWindow({
        width: 1200,
        height: 800,
        title: "Cognitive Load Measurer",
        webPreferences: {
            nodeIntegration: false,
            contextIsolation: true,
        },
        show: false
    });

    mainWindow.webContents.setWindowOpenHandler(() => ({ action: 'deny' }));
    mainWindow.removeMenu();

    // Window event handlers
    mainWindow.once('ready-to-show', () => {
        if (splashWindow) {
            splashWindow.close();
        }
        mainWindow?.show();
        mainWindow?.maximize();
        log("✓ Main window displayed");
    });

    mainWindow.on('closed', () => {
        mainWindow = null;
    });

    try {
        log("Starting server...");
        await startServer();

        log("Waiting for server to be ready...");
        await new Promise(resolve => setTimeout(resolve, 2000));

        const url = `http://localhost:${SERVER_PORT}`;
        log(`Loading URL: ${url}`);
        await mainWindow.loadURL(url);

        log("✓ Application ready!");
    } catch (error) {
        log(`Failed to start application: ${error}`);

        if (splashWindow) {
            splashWindow.close();
        }

        await dialog.showMessageBox({
            type: 'error',
            title: 'Startup Error',
            message: 'Failed to start the application',
            detail: `Error: ${error}`
        });

        app.quit();
    }
};

// ==========================================
// APPLICATION LIFECYCLE
// ==========================================

const initializeApplication = async (): Promise<void> => {
    try {
        log("App ready, initializing application...");

        // Show splash screen immediately
        createSplashWindow();

        // Start loading the main application
        await createMainWindow();

    } catch (error) {
        log(`Failed to initialize application: ${error}`);
        app.quit();
    }
};

const cleanup = async (): Promise<void> => {
    try {
        log("Cleaning up application...");
        await killServerProcess();
        if (splashWindow) splashWindow.close();
        if (mainWindow) mainWindow.close();
        log("✓ Cleanup completed");
    } catch (error) {
        log(`Error during cleanup: ${error}`);
    }
};

// ==========================================
// EVENT HANDLERS
// ==========================================

// App ready
app.whenReady().then(initializeApplication);

// Window management
app.on("window-all-closed", async () => {
    log("All windows closed");
    await cleanup();
    if (process.platform !== "darwin") {
        app.quit();
    }
});

app.on("before-quit", async () => {
    log("App quitting...");
    await cleanup();
});

app.on("activate", async () => {
    // On macOS, re-create window when dock icon is clicked
    if (!mainWindow) {
        await createMainWindow();
    }
});

// Process error handling
process.on('uncaughtException', (error) => {
    log(`Uncaught exception: ${error}`);
});

process.on('unhandledRejection', (reason, promise) => {
    log(`Unhandled rejection at: ${promise}, reason: ${reason}`);
});

// System signals
process.on('SIGINT', async () => {
    log("Received SIGINT, shutting down gracefully...");
    await cleanup();
    app.quit();
});

process.on('SIGTERM', async () => {
    log("Received SIGTERM, shutting down gracefully...");
    await cleanup();
    app.quit();
});

app.on("before-quit", async () => {
    log("App quitting...");
    await killServerProcess();
});

// Handle system signals
process.on('SIGINT', async () => {
    log("Received SIGINT, shutting down gracefully...");
    await killServerProcess();
    app.quit();
});

process.on('SIGTERM', async () => {
    log("Received SIGTERM, shutting down gracefully...");
    await killServerProcess();
    app.quit();
});