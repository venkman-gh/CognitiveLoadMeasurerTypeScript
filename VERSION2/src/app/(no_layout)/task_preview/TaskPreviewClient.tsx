'use client';

import { TaskWithShapes } from '@/lib/database/models';
import TaskGrid from '@/components/shared/TaskGrid';

interface TaskPreviewClientProps {
	task: TaskWithShapes;
}

export default function TaskPreviewClient({ task }: TaskPreviewClientProps) {
	return (
		<div className='w-screen h-screen overflow-hidden bg-black'>
			<TaskGrid
				task={task}
				mode='fullscreen'
				showSolution={false}
				interactive={false}
				className='w-full h-full'
			/>
		</div>
	);
}
