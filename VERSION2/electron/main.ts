import { app, BrowserWindow } from "electron";
import { spawn, ChildProcess } from "child_process";
import path from "path";
import { promises as fs } from "fs";
import { fileURLToPath } from "url";

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

let serverProcess: ChildProcess | null = null;
const SERVER_PORT = 4000;

// Add logging function that works in both dev and production
const log = (message: string) => {
    console.log(`${new Date().toISOString()} - ${message}`);
    // In production, you might want to write to a file
    if (app.isPackaged) {
        const logPath = path.join(app.getPath('userData'), 'app.log');
        fs.appendFile(logPath, `${new Date().toISOString()} - ${message}\n`).catch(() => { });
    }
};

const startServer = async (): Promise<void> => {
    return new Promise(async (resolve, reject) => {
        const isDev = !app.isPackaged;

        log(`Starting server - isDev: ${isDev}, isPackaged: ${app.isPackaged}`);
        log(`Current directory: ${__dirname}`);

        if (isDev) {
            // In development, use npm run dev
            log("Starting development server...");
            serverProcess = spawn("npm", ["run", "dev"], {
                env: {
                    ...process.env,
                    PORT: SERVER_PORT.toString(),
                },
                stdio: "pipe",
                shell: true,
                detached: false // Keep attached so we can kill the tree
            });
        } else {
            log('Starting production server...');

            serverProcess = spawn("npm", ["run", "start"], {
                env: {
                    ...process.env,
                    PORT: SERVER_PORT.toString(),
                },
                stdio: "pipe",
                shell: true,
                detached: false // Keep attached so we can kill the tree
            });
        }

        let serverReady = false;

        serverProcess.stdout?.on("data", (data) => {
            const output = data.toString();
            log(`Server stdout: ${output}`);

            if ((output.includes("Ready") || output.includes("started") || output.includes("Local:") || output.includes("localhost")) && !serverReady) {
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
    });
};

const createWindow = async () => {
    log("Creating window...");

    const win = new BrowserWindow({
        width: 1200,
        height: 800,
        title: "Cognitive Load Measurer",
        webPreferences: {
            nodeIntegration: false,
            contextIsolation: true,
        },
        show: false // Don't show until ready
    });

    // Show window when ready to prevent white flash
    win.once('ready-to-show', () => {
        win.show();
        win.maximize();
    });

    win.removeMenu();

    try {
        log("Starting server...");
        await startServer();

        log("Waiting for server to be ready...");
        await new Promise(resolve => setTimeout(resolve, 2000));

        const url = `http://localhost:${SERVER_PORT}`;
        log(`Loading URL: ${url}`);
        await win.loadURL(url);

        log("✓ Application ready!");
    } catch (error) {
        log(`Failed to start application: ${error}`);

        // Show error dialog
        const { dialog } = await import('electron');
        dialog.showErrorBox('Startup Error', `Failed to start server: ${error}`);

        app.quit();
    }
};

const killProcessTree = async (pid: number): Promise<void> => {
    if (process.platform === 'win32') {
        // On Windows, use taskkill to kill the process tree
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
                resolve(); // Still resolve to continue cleanup
            });
        });
    } else {
        // On Unix-like systems, kill the process group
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

        // Kill the entire process tree first
        try {
            await killProcessTree(pid);
            log("✓ Process tree killed");
        } catch (error) {
            log(`Error killing process tree: ${error}`);
        }

        // Set a timeout to force kill if graceful shutdown fails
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
        }, 2000); // Reduced timeout since we already killed the tree

        // Try graceful shutdown
        serverProcess!.on('exit', (code, signal) => {
            log(`Server process exited with code ${code} and signal ${signal}`);
            clearTimeout(forceKillTimeout);
            serverProcess = null;
            resolve();
        });

        // Send SIGTERM for graceful shutdown
        try {
            const killed = serverProcess!.kill('SIGTERM');
            if (killed) {
                log("✓ SIGTERM sent to server process");
            } else {
                log("⚠ Failed to send SIGTERM");
                clearTimeout(forceKillTimeout);
                serverProcess = null;
                resolve();
            }
        } catch (error) {
            log(`Error killing process: ${error}`);
            clearTimeout(forceKillTimeout);
            serverProcess = null;
            resolve();
        }
    });
};

// Handle unhandled errors
process.on('uncaughtException', (error) => {
    log(`Uncaught exception: ${error}`);
});

process.on('unhandledRejection', (reason, promise) => {
    log(`Unhandled rejection at: ${promise}, reason: ${reason}`);
});

app.whenReady().then(() => {
    log("App ready, creating window...");
    createWindow();
});

app.on("window-all-closed", async () => {
    log("All windows closed");
    await killServerProcess();
    if (process.platform !== "darwin") app.quit();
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