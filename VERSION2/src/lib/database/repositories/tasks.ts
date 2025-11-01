import { db } from '@/db';
import { tasks, shapeImages, taskConfigurationShapeImages } from '@/db/schema';
import { eq } from 'drizzle-orm';
import { Task } from '../models/task';
import { randomUUID } from 'crypto';

class TaskRepository {
    // Helper to convert binary/Uint8Array to base64 string
    private toBase64(data: unknown): string {
        if (typeof data === 'string') return data;
        if (data instanceof Uint8Array) return Buffer.from(data).toString('base64');
        return String(data ?? '');
    }

    // Join shapes and animation config onto the provided tasks
    // Returns Task objects with their `shapes` populated (including solution shape).
    private async _addShapes(tasksList: Task[]): Promise<Task[]> {
        const tasksWithShapes: Task[] = [];

        for (const task of tasksList) {
            // Fetch ALL shapes with their animation settings (including solution)
            const allShapesData = await db.select({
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

            // Always include the task, even if it has no shapes yet
            tasksWithShapes.push({
                ...task,
                shapes: allShapesData.map(shape => ({
                    id: shape.shapeImageId,
                    fileName: shape.fileName,
                    fileExtension: shape.fileExtension,
                    data: this.toBase64(shape.data),
                    createdAt: shape.shapeCreatedAt,
                    updateAt: shape.shapeUpdateAt,
                    rotationSpeed: shape.rotationSpeed,
                    rotateClockwise: shape.rotateClockwise,
                    useOrbit: shape.useOrbit,
                })),
            });
        }

        return tasksWithShapes;
    }

    async getAll(): Promise<Task[]> {
        const baseTasks = await db.select().from(tasks);
        if (!baseTasks || baseTasks.length === 0) return [];
        return await this._addShapes(baseTasks as Task[]);
    }

    async getById(id: string): Promise<Task | null> {
        const rows = await db.select().from(tasks).where(eq(tasks.id, id)).limit(1);
        if (!rows[0]) return null;
        const [withShapes] = await this._addShapes([rows[0] as Task]);
        return withShapes ?? null;
    }

    async create(task: Omit<Task, 'id' | 'createdAt' | 'updateAt' | 'shapes'>): Promise<Task | null> {
        try {
            const newId = randomUUID();
            const now = new Date().toISOString();

            await db.insert(tasks).values({
                id: newId,
                ...task,
                createdAt: now,
                updateAt: now,
            });
            return await this.getById(newId);
        } catch (error) {
            console.error('Error creating task:', error);
            throw error;
        }
    }

    async update(id: string, task: Partial<Omit<Task, 'shapes'>>): Promise<boolean> {
        try {
            // eslint-disable-next-line @typescript-eslint/no-unused-vars
            const { id: _unusedId, createdAt: _unusedCreatedAt, ...updates } = {
                ...task,
                updateAt: new Date().toISOString(),
                id: undefined,
                createdAt: undefined,
            };
            const result = await db.update(tasks).set(updates).where(eq(tasks.id, id));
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
        } catch (error) {
            console.error('Error deleting task:', error);
            throw error;
        }
    }
}

export const taskRepository = new TaskRepository();
export default TaskRepository;