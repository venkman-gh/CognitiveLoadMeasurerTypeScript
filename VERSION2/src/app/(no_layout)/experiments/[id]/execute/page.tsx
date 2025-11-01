import { experimentRepository } from '@/lib/database/repositories/experiments';
import ExperimentExecuteClient from './ExperimentExecuteClient';
import { redirect } from 'next/navigation';

interface PageProps {
	params: Promise<{ id: string }>;
}

export default async function ExperimentExecutePage({ params }: PageProps) {
	const { id } = await params;

	// Fetch experiment details
	const experiment = await experimentRepository.getById(id);

	if (!experiment) {
		redirect('/experiments');
	}

	// Fetch task IDs for this experiment
	const taskAssignments = await experimentRepository.getExperimentTasks(id);
	const taskIds = taskAssignments.map(t => t.taskId);

	if (taskIds.length === 0) {
		return (
			<div className='w-screen h-screen flex items-center justify-center'>
				<div className='text-center space-y-4'>
					<h1 className='text-2xl font-bold'>No Tasks Configured</h1>
					<p className='text-muted-foreground'>
						This experiment has no tasks assigned yet.
					</p>
				</div>
			</div>
		);
	}

	return (
		<ExperimentExecuteClient
			experimentId={id}
			experimentTitle={experiment.title}
			experimentDescription={experiment.description || undefined}
			debriefingDescription={experiment.debriefingDescription || undefined}
			taskIds={taskIds}
			randomizeTasks={experiment.randomizeTasks === 1}
		/>
	);
}
