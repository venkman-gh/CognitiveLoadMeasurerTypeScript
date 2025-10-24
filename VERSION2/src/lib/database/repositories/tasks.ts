import { db } from '@/db';
import { tasks, shapeImages, taskConfigurationShapeImages } from '@/db/schema';
import { eq } from 'drizzle-orm';
import { Task, TaskWithShapes } from '../models/task';
// import { Task, TaskWithCounts, TaskWithDetails, TaskWithShapes } from '../models/task';
import { randomUUID } from 'crypto';

class TaskQueryBuilder {
    private includeShapes = false;
    private includeCounts = false;
    private includeDetails = false;
    private taskId: string | null = null;

    withShapes() {
        this.includeShapes = true;
        return this;
    }

    withCounts() {
        this.includeCounts = true;
        return this;
    }

    withDetails() {
        this.includeDetails = true;
        return this;
    }

    forId(id: string) {
        this.taskId = id;
        return this;
    }

    async execute(): Promise<Task | TaskWithShapes | Task[] | TaskWithShapes[] | null> {
        // Start with base query
        const baseTasks = this.taskId
            ? await db.select().from(tasks).where(eq(tasks.id, this.taskId)).limit(1)
            : await db.select().from(tasks);

        const taskList: Task[] = this.taskId ? [baseTasks[0]] : baseTasks;

        if (!taskList.length || !taskList[0]) {
            return this.taskId ? null : [];
        }

        // Apply transformations based on flags
        if (this.includeShapes) {
            const withShapes = await this._addShapes(taskList);
            return this.taskId ? withShapes[0] ?? null : withShapes;
        }

        // if (this.includeCounts) {
        //     const withCounts = await this._addCounts(taskList);
        //     return this.taskId ? withCounts[0] ?? null : withCounts;
        // }

        // if (this.includeDetails) {
        //     const withDetails = await this._addDetails(taskList);
        //     return this.taskId ? withDetails[0] ?? null : withDetails;
        // }

        return this.taskId ? taskList[0] ?? null : taskList;
    }

    private async _addShapes(tasks: Task[]): Promise<TaskWithShapes[]> {
        const toBase64 = (data: unknown): string => {
            if (typeof data === 'string') return data;
            if (data instanceof Uint8Array) {
                return Buffer.from(data).toString('base64');
            }
            return String(data);
        };

        const tasksWithShapes: TaskWithShapes[] = [];

        for (const task of tasks) {
            const solutionShapeData = await db.select()
                .from(shapeImages)
                .where(eq(shapeImages.id, task.solutionShapeImageId))
                .limit(1);

            if (!solutionShapeData[0]) continue;

            // Fetch first default shape (for backwards compatibility)
            const defaultShapeData = await db.select({
                id: shapeImages.id,
                fileName: shapeImages.fileName,
                fileExtension: shapeImages.fileExtension,
                data: shapeImages.data,
                createdAt: shapeImages.createdAt,
                updateAt: shapeImages.updateAt
            })
                .from(taskConfigurationShapeImages)
                .innerJoin(shapeImages, eq(taskConfigurationShapeImages.shapeImageId, shapeImages.id))
                .where(eq(taskConfigurationShapeImages.taskConfigurationId, task.id))
                .limit(1);

            if (!defaultShapeData[0]) continue;

            // Fetch ALL shapes with their animation settings
            const allShapesData = await db.select({
                id: taskConfigurationShapeImages.id,
                shapeImageId: shapeImages.id,
                fileName: shapeImages.fileName,
                fileExtension: shapeImages.fileExtension,
                data: shapeImages.data,
                shapeCreatedAt: shapeImages.createdAt,
                shapeUpdateAt: shapeImages.updateAt,
                rotationSpeed: taskConfigurationShapeImages.rotationSpeed,
                rotateClockwise: taskConfigurationShapeImages.rotateClockwise,
                useOrbit: taskConfigurationShapeImages.useOrbit,
            })
                .from(taskConfigurationShapeImages)
                .innerJoin(shapeImages, eq(taskConfigurationShapeImages.shapeImageId, shapeImages.id))
                .where(eq(taskConfigurationShapeImages.taskConfigurationId, task.id));

            tasksWithShapes.push({
                ...task,
                defaultShape: {
                    ...defaultShapeData[0],
                    data: toBase64(defaultShapeData[0].data)
                },
                solutionShape: {
                    ...solutionShapeData[0],
                    data: toBase64(solutionShapeData[0].data)
                },
                shapes: allShapesData.map(shape => ({
                    id: shape.id,
                    shapeImage: {
                        id: shape.shapeImageId,
                        fileName: shape.fileName,
                        fileExtension: shape.fileExtension,
                        data: toBase64(shape.data),
                        createdAt: shape.shapeCreatedAt,
                        updateAt: shape.shapeUpdateAt,
                    },
                    rotationSpeed: shape.rotationSpeed,
                    rotateClockwise: shape.rotateClockwise,
                    useOrbit: shape.useOrbit,
                }))
            });
        }

        return tasksWithShapes;
    }

    // private async _addCounts(tasks: Task[]): Promise<TaskWithCounts[]> {
    //     // Implementation for adding counts
    //     // ...existing code...
    //     return tasks as TaskWithCounts[];
    // }

    // private async _addDetails(tasks: Task[]): Promise<TaskWithDetails[]> {
    //     // Implementation for adding details
    //     // ...existing code...
    //     return tasks as TaskWithDetails[];
    // }
}

class TaskRepository {
    // Start a query builder
    query() {
        return new TaskQueryBuilder();
    }

    // Keep simple convenience methods
    async getAll(): Promise<Task[]> {
        return this.query().execute() as Promise<Task[]>;
    }

    async getAllWithShapes(): Promise<TaskWithShapes[]> {
        return this.query().withShapes().execute() as Promise<TaskWithShapes[]>;
    }

    async getById(id: string): Promise<Task | null> {
        return this.query().forId(id).execute() as Promise<Task | null>;
    }

    async getByIdWithShapes(id: string): Promise<TaskWithShapes | null> {
        return this.query().forId(id).withShapes().execute() as Promise<TaskWithShapes | null>;
    }

    async create(task: Omit<Task, 'id' | 'createdAt' | 'updateAt'>): Promise<Task | null> {
        try {
            const newId = randomUUID();
            const now = new Date().toISOString();

            await db.insert(tasks).values({
                id: newId,
                ...task,
                createdAt: now,
                updateAt: now
            });
            return await this.getById(newId);
        } catch (error) {
            console.error('Error creating task:', error);
            throw error;
        }
    }

    async update(id: string, task: Partial<Task>): Promise<boolean> {
        try {
            const updates = {
                ...task,
                updateAt: new Date().toISOString()
            };
            delete updates.id;
            delete updates.createdAt;
            const result = await db.update(tasks)
                .set(updates)
                .where(eq(tasks.id, id));
            return result.changes > 0;
        } catch (error) {
            console.error('Error updating task:', error);
            throw error;
        }
    }

    async delete(id: string): Promise<boolean> {
        try {
            const result = await db.delete(tasks).where(eq(tasks.id, id));
            return result.changes > 0;
        }
        catch (error) {
            console.error('Error deleting task:', error);
            throw error;
        }
    }

}

export const taskRepository = new TaskRepository();
export default TaskRepository;