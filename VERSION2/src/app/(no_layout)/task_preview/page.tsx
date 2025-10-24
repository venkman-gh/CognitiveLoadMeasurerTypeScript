import { taskRepository } from '@/lib/database/repositories';
import TaskPreviewClient from './TaskPreviewClient';

export default async function TaskPreviewPage() {
	const randomTask = await taskRepository.getByIdWithShapes(
		'17182406-54A5-4A60-BFE7-CC0FDF8642A0'
	);
	// const randomTask = mockTasks[Math.floor(Math.random() * mockTasks.length)];

	if (!randomTask || !randomTask.defaultShape || !randomTask.solutionShape) {
		return (
			<div className='w-screen h-screen flex items-center justify-center'>
				<div className='text-center'>
					<h1 className='text-2xl font-bold mb-2'>Task Not Configured</h1>
					<p className='text-muted-foreground'>
						Selected task has no shapes configured
					</p>
				</div>
			</div>
		);
	}

	return (
		<TaskPreviewClient
			task={randomTask}
		/>
	);
}
