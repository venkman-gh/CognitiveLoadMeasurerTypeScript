import { taskRepository } from '@/lib/database/repositories';
import TasksClient from './components/TasksClient';

export default async function ShapesPage() {
    const tasks = await taskRepository.getAllWithShapes();

    return <TasksClient initialTasks={tasks}/>
}
