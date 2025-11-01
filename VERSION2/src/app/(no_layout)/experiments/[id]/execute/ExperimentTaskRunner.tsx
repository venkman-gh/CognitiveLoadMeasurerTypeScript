'use client';

import { useState, useEffect, useCallback } from 'react';
import TaskGrid from '@/components/shared/TaskGrid';
import { Task } from '@/lib/database/models';
import { toast } from 'sonner';

interface ExperimentTaskRunnerProps {
	participantExperimentId: string;
	taskIds: string[];
	debriefingDescription?: string;
	onComplete: () => void;
}

export default function ExperimentTaskRunner({
	participantExperimentId,
	taskIds,
	debriefingDescription,
	onComplete,
}: ExperimentTaskRunnerProps) {
	const [currentTaskIndex, setCurrentTaskIndex] = useState(0);
	const [currentTask, setCurrentTask] = useState<Task | null>(null);
	const [isLoading, setIsLoading] = useState(true);
	const [clickCount, setClickCount] = useState(0);
	const [taskStartTime, setTaskStartTime] = useState<number>(Date.now());
	const [showDebriefing, setShowDebriefing] = useState(false);

	// Load current task
	useEffect(() => {
		const loadTask = async () => {
			if (currentTaskIndex >= taskIds.length) {
				// All tasks completed
				if (debriefingDescription) {
					setShowDebriefing(true);
				} else {
					onComplete();
				}
				return;
			}

			setIsLoading(true);
			try {
				const response = await fetch(`/api/tasks/${taskIds[currentTaskIndex]}`);
				if (!response.ok) {
					throw new Error('Failed to load task');
				}
				const task = await response.json();
				setCurrentTask(task);
				setClickCount(0);
				setTaskStartTime(Date.now());
			} catch (error) {
				console.error('Error loading task:', error);
				toast.error('Failed to load task');
			} finally {
				setIsLoading(false);
			}
		};

		loadTask();
	}, [currentTaskIndex, taskIds, debriefingDescription, onComplete]);

	const handleTaskComplete = useCallback(
		async (isCorrect: boolean, clicks: number) => {
			if (!currentTask) return;

			const duration = Date.now() - taskStartTime;

			try {
				// Record task completion
				await fetch('/api/participants/tasks', {
					method: 'POST',
					headers: { 'Content-Type': 'application/json' },
					body: JSON.stringify({
						participantExperimentId,
						taskConfigurationId: currentTask.id,
						windowWidth: window.innerWidth,
						windowHeight: window.innerHeight,
						duration: duration, // Send milliseconds, will be formatted on server
						nrOfClicks: clicks,
					}),
				});

				// Move to next task
				setCurrentTaskIndex(prev => prev + 1);
			} catch (error) {
				console.error('Error recording task completion:', error);
				toast.error('Failed to record task completion');
			}
		},
		[currentTask, participantExperimentId, taskStartTime]
	);

	const handleCellClick = useCallback(
		(row: number, col: number, isCorrect: boolean) => {
			const newClickCount = clickCount + 1;
			setClickCount(newClickCount);

			if (isCorrect) {
				handleTaskComplete(true, newClickCount);
			}
		},
		[clickCount, handleTaskComplete]
	);

	if (showDebriefing) {
		return (
			<div className='w-screen h-screen flex items-center justify-center bg-background p-8'>
				<div className='max-w-2xl space-y-6 text-center'>
					<h1 className='text-4xl font-bold'>Experiment Complete!</h1>
					<div className='text-lg text-muted-foreground whitespace-pre-line'>
						{debriefingDescription}
					</div>
					<button
						onClick={onComplete}
						className='px-6 py-3 bg-blue-500 text-white rounded-lg hover:bg-blue-600 transition-colors'>
						Finish
					</button>
				</div>
			</div>
		);
	}

	if (isLoading || !currentTask) {
		return (
			<div className='w-screen h-screen flex items-center justify-center'>
				<div className='h-12 w-12 animate-spin rounded-full border-4 border-blue-500 border-t-transparent' />
			</div>
		);
	}

	return (
		<div className='w-screen h-screen overflow-hidden bg-black'>
			{/* Progress indicator */}
			<div className='absolute top-4 left-4 text-white text-sm bg-black/50 px-3 py-1 rounded'>
				Task {currentTaskIndex + 1} of {taskIds.length}
			</div>

			{/* Task Grid */}
			<TaskGrid
				task={currentTask}
				mode='fullscreen'
				showSolution={false}
				interactive={true}
				animated={currentTask.enableAnimation === 1}
				onCellClick={handleCellClick}
				className='w-full h-full'
			/>
		</div>
	);
}
