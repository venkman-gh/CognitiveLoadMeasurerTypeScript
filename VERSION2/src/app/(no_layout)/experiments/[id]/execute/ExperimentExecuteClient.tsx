'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
import {
	Dialog,
	DialogContent,
	DialogDescription,
	DialogFooter,
	DialogHeader,
	DialogTitle,
} from '@/components/ui/dialog';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import { toast } from 'sonner';
import ExperimentTaskRunner from './ExperimentTaskRunner';

interface ExperimentExecuteClientProps {
	experimentId: string;
	experimentTitle: string;
	experimentDescription?: string;
	debriefingDescription?: string;
	taskIds: string[];
	randomizeTasks: boolean;
}

export default function ExperimentExecuteClient({
	experimentId,
	experimentTitle,
	experimentDescription,
	debriefingDescription,
	taskIds,
	randomizeTasks,
}: ExperimentExecuteClientProps) {
	const router = useRouter();
	const [showNameDialog, setShowNameDialog] = useState(true);
	const [participantName, setParticipantName] = useState('');
	const [isStarting, setIsStarting] = useState(false);
	const [sessionStarted, setSessionStarted] = useState(false);
	const [participantExperimentId, setParticipantExperimentId] = useState<
		string | null
	>(null);
	const [orderedTaskIds, setOrderedTaskIds] = useState<string[]>([]);

	const handleStartExperiment = async () => {
		if (!participantName.trim()) {
			toast.error('Please enter your name');
			return;
		}

		setIsStarting(true);
		try {
			const response = await fetch(`/api/experiments/${experimentId}/start`, {
				method: 'POST',
				headers: { 'Content-Type': 'application/json' },
				body: JSON.stringify({ participantName: participantName.trim() }),
			});

			if (!response.ok) {
				const error = await response.json();
				throw new Error(error.error || 'Failed to start experiment');
			}

			const data = await response.json();
			setParticipantExperimentId(data.participantExperimentId);

			// Randomize task order if needed
			const tasks = randomizeTasks
				? [...taskIds].sort(() => Math.random() - 0.5)
				: taskIds;
			setOrderedTaskIds(tasks);

			setShowNameDialog(false);
			setSessionStarted(true);
		} catch (error: unknown) {
			console.error('Error starting experiment:', error);
			const message =
				error instanceof Error ? error.message : 'Failed to start experiment';
			toast.error(message);
		} finally {
			setIsStarting(false);
		}
	};

	const handleExperimentComplete = () => {
		// Show debriefing if available
		if (debriefingDescription) {
			toast.success('Experiment completed! Thank you for participating.');
		}
		router.push('/experiments');
	};

	return (
		<>
			{/* Participant Name Dialog */}
			<Dialog open={showNameDialog} onOpenChange={setShowNameDialog}>
				<DialogContent>
					<DialogHeader>
						<DialogTitle>Welcome to {experimentTitle}</DialogTitle>
						<DialogDescription>
							{experimentDescription ||
								'Please enter your name to begin the experiment.'}
						</DialogDescription>
					</DialogHeader>
					<div className='space-y-4 py-4'>
						<div className='space-y-2'>
							<Label htmlFor='participantName'>Your Name</Label>
							<Input
								id='participantName'
								placeholder='Enter your name'
								value={participantName}
								onChange={e => setParticipantName(e.target.value)}
								onKeyDown={e => {
									if (e.key === 'Enter') {
										handleStartExperiment();
									}
								}}
								disabled={isStarting}
								autoFocus
							/>
						</div>
					</div>
					<DialogFooter>
						<Button
							variant='outline'
							onClick={() => router.push('/experiments')}
							disabled={isStarting}>
							Cancel
						</Button>
						<Button
							onClick={handleStartExperiment}
							disabled={isStarting || !participantName.trim()}>
							{isStarting ? 'Starting...' : 'Start Experiment'}
						</Button>
					</DialogFooter>
				</DialogContent>
			</Dialog>

			{/* Experiment Task Runner */}
			{sessionStarted && participantExperimentId && (
				<ExperimentTaskRunner
					participantExperimentId={participantExperimentId}
					taskIds={orderedTaskIds}
					debriefingDescription={debriefingDescription}
					onComplete={handleExperimentComplete}
				/>
			)}
		</>
	);
}
