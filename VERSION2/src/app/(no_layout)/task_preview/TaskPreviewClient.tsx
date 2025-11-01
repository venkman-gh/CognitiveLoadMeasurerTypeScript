'use client';

import { Task } from '@/lib/database/models';
import TaskGrid from '@/components/shared/TaskGrid';
import { useRouter } from 'next/navigation';
import { useEffect, useCallback } from 'react';

interface TaskPreviewClientProps {
	task: Task;
}

export default function TaskPreviewClient({ task }: TaskPreviewClientProps) {
	const router = useRouter();

	const handleReturn = useCallback(() => {
		router.push('/tasks');
		// router.back();
	}, [router]);

	useEffect(() => {
		// Handle any key press
		const handleKeyDown = (e: KeyboardEvent) => {
			e.preventDefault();
			handleReturn();
		};

		window.addEventListener('keydown', handleKeyDown);

		return () => {
			window.removeEventListener('keydown', handleKeyDown);
		};
	}, [handleReturn]);

	return (
		<div
			className='w-screen h-screen overflow-hidden bg-black cursor-pointer'
			onClick={handleReturn}
			role='button'
			tabIndex={0}
			aria-label='Click anywhere or press any key to return to tasks'>
			<TaskGrid
				task={task}
				mode='fullscreen'
				showSolution={false}
				interactive={false}
				animated={true}
				className='w-full h-full'
			/>
		</div>
	);
}
