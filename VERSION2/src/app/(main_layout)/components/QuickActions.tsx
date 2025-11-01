'use client';

import { useState } from 'react';
import { Button } from '@/components/ui/button';
import {
	Card,
	CardContent,
	CardDescription,
	CardHeader,
	CardTitle,
} from '@/components/ui/card';
import { Plus, Upload } from 'lucide-react';
import AddResearcherDialog from '@/app/(main_layout)/researchers/components/AddResearcherDialog';
import AddExperimentDialog from '@/app/(main_layout)/experiments/components/AddExperimentDialog';
import AddTaskDialog from '@/app/(main_layout)/tasks/components/AddTaskDialog';
import AddShapeDialogs from '@/app/(main_layout)/shapes/components/AddShapeDialogs';
import { useRouter } from 'next/navigation';
import type { Researcher, Task } from '@/lib/database/models';

interface QuickActionsProps {
	researchers: Researcher[];
	tasks: Task[];
}

export default function QuickActions({
	researchers,
	tasks,
}: QuickActionsProps) {
	const router = useRouter();
	const [isResearcherDialogOpen, setIsResearcherDialogOpen] = useState(false);
	const [isExperimentDialogOpen, setIsExperimentDialogOpen] = useState(false);
	const [isTaskDialogOpen, setIsTaskDialogOpen] = useState(false);
	const [isShapeDialogOpen, setIsShapeDialogOpen] = useState(false);
	const [isImportShapeDialogOpen, setIsImportShapeDialogOpen] = useState(false);

	const handleRefresh = () => {
		router.refresh();
	};

	return (
		<>
			<Card>
				<CardHeader>
					<CardTitle>Quick Actions</CardTitle>
					<CardDescription>Common tasks to get you started</CardDescription>
				</CardHeader>

				<CardContent className='space-y-4'>
					<div className='grid gap-2'>
						<Button
							variant='outline'
							className='w-full justify-start'
							onClick={() => setIsResearcherDialogOpen(true)}>
							<Plus />
							Add <span className='text-blue-600'>Researcher</span>
						</Button>

						<Button
							variant='outline'
							className='w-full justify-start'
							onClick={() => setIsExperimentDialogOpen(true)}>
							<Plus />
							Create <span className='text-red-600'>Experiment</span>
						</Button>

						<Button
							variant='outline'
							className='w-full justify-start'
							onClick={() => setIsTaskDialogOpen(true)}>
							<Plus />
							Create <span className='text-yellow-600'>Task</span>
						</Button>

						<div className='grid grid-cols-2 gap-2'>
							<Button
								variant='outline'
								className='justify-start'
								onClick={() => setIsShapeDialogOpen(true)}>
								<Plus />
								Create <span className='text-green-600'>Shape</span>
							</Button>

							<Button
								variant='outline'
								className='justify-start'
								onClick={() => setIsImportShapeDialogOpen(true)}>
								<Upload />
								Import <span className='text-green-600'>Shape</span>
							</Button>
						</div>
					</div>
				</CardContent>
			</Card>

			{/* Controlled Dialogs - hidden triggers */}
			<AddResearcherDialog
				onResearcherAdded={handleRefresh}
				open={isResearcherDialogOpen}
				onOpenChange={setIsResearcherDialogOpen}
				hideTrigger={true}
			/>

			<AddExperimentDialog
				researchers={researchers}
				tasks={tasks}
				onExperimentAdded={handleRefresh}
				open={isExperimentDialogOpen}
				onOpenChange={setIsExperimentDialogOpen}
				hideTrigger={true}
			/>

			<AddTaskDialog
				onTaskAdded={handleRefresh}
				open={isTaskDialogOpen}
				onOpenChange={setIsTaskDialogOpen}
				hideTrigger={true}
			/>

			<AddShapeDialogs
				onShapeAdded={handleRefresh}
				openCreate={isShapeDialogOpen}
				onOpenCreateChange={setIsShapeDialogOpen}
				openImport={isImportShapeDialogOpen}
				onOpenImportChange={setIsImportShapeDialogOpen}
				hideTriggers={true}
			/>
		</>
	);
}
