import { taskRepository } from '@/lib/database/repositories';
import TaskPreviewClient from './TaskPreviewClient';

interface TaskPreviewPageProps {
	searchParams: Promise<{ id?: string }>;
}

export default async function TaskPreviewPage({
	searchParams,
}: TaskPreviewPageProps) {
	const params = await searchParams;
	const taskId = params.id;

	if (!taskId) {
		return (
			<div className='w-screen h-screen flex items-center justify-center'>
				<div className='text-center'>
					<h1 className='text-2xl font-bold mb-2'>No Task Selected</h1>
					<p className='text-muted-foreground'>
						Please provide a task ID in the URL (e.g., ?id=task-id)
					</p>
				</div>
			</div>
		);
	}

	const task = await taskRepository.getById(taskId);

	if (!task || !task.solutionShapeImageId) {
		return (
			<div className='w-screen h-screen flex items-center justify-center'>
				<div className='text-center'>
					<h1 className='text-2xl font-bold mb-2'>Task Not Found</h1>
					<p className='text-muted-foreground'>
						The requested task does not exist or has no shapes configured
					</p>
				</div>
			</div>
		);
	}

	return <TaskPreviewClient task={task} />;
}
