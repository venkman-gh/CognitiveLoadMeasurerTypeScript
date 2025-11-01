import { Button } from '@/components/ui/button';
import { Task } from '@/lib/database/models';
import { useState } from 'react';
import { Eye, Pencil, Trash2 } from 'lucide-react';
import { useRouter } from 'next/navigation';
import {
	Tooltip,
	TooltipContent,
	TooltipTrigger,
} from '@/components/ui/tooltip';
import {
	Dialog,
	DialogClose,
	DialogContent,
	DialogDescription,
	DialogFooter,
	DialogHeader,
	DialogTitle,
} from '@/components/ui/dialog';
import EditTaskDialog from './EditTaskDialog';
import { toast } from 'sonner';
import { Card, CardContent } from '@/components/ui/card';

interface TaskActionDialogsProps {
	task: Task;
	onTaskUpdated: (updatedTask: Task) => void;
	onTaskDeleted: (deletedTask: Task) => void;
}

export default function TaskActionDialogs({
	task,
	onTaskUpdated,
	onTaskDeleted,
}: TaskActionDialogsProps) {
	const router = useRouter();
	const [isEditOpen, setIsEditOpen] = useState(false);
	const [isDeleteOpen, setIsDeleteOpen] = useState(false);
	const [isSubmitting, setIsSubmitting] = useState(false);

	const handleViewTask = () => {
		router.push(`/task_preview?id=${task.id}`);
	};

	async function handleDeleteTask() {
		setIsSubmitting(true);

		try {
			toast.promise(
				async () => {
					const response = await fetch(`/api/tasks/${task.id}`, {
						method: 'DELETE',
					});

					if (!response.ok) {
						const error = await response.json();
						throw new Error(error.error || 'Failed to delete task');
					}

					onTaskDeleted(task);
					setIsDeleteOpen(false);
				},
				{
					loading: 'Deleting task...',
					success: 'Task deleted successfully',
					error: 'Failed to delete task',
				}
			);
		} catch (error) {
			console.error('Error deleting task:', error);
		} finally {
			setIsSubmitting(false);
		}
	}

	return (
		<div className='space-x-2'>
			{/* View button */}
			<Tooltip>
				<TooltipTrigger asChild>
					<Button variant='ghost' size='sm' onClick={handleViewTask}>
						<Eye />
					</Button>
				</TooltipTrigger>
				<TooltipContent>
					<p>View this task in fullscreen</p>
				</TooltipContent>
			</Tooltip>

			{/* Edit button */}
			<Tooltip>
				<TooltipTrigger asChild>
					<Button variant='ghost' size='sm' onClick={() => setIsEditOpen(true)}>
						<Pencil />
					</Button>
				</TooltipTrigger>
				<TooltipContent>
					<p>Edit task</p>
				</TooltipContent>
			</Tooltip>

			<Tooltip>
				<TooltipTrigger asChild>
					<Button
						className='text-red-600 hover:text-red-700 hover:bg-red-50'
						variant='ghost'
						size='sm'
						onClick={() => setIsDeleteOpen(true)}>
						<Trash2 />
					</Button>
				</TooltipTrigger>
				<TooltipContent>
					<p>Delete task</p>
				</TooltipContent>
			</Tooltip>

			{/* Edit Task Dialog */}
			<EditTaskDialog
				task={task}
				open={isEditOpen}
				onOpenChange={setIsEditOpen}
				onTaskUpdated={onTaskUpdated}
			/>

			{/* Delete Task Dialog */}
			<Dialog open={isDeleteOpen} onOpenChange={setIsDeleteOpen}>
				<DialogContent>
					<DialogHeader>
						<DialogTitle>Delete Task</DialogTitle>
						<DialogDescription>
							Are you sure you want to delete this task? This action cannot be
							undone.
						</DialogDescription>
					</DialogHeader>

					{/* Task Preview */}
					<div className='space-y-4'>
						<Card>
							<CardContent>
								<div className='flex justify-between'>
									<p className='text-muted-foreground'>Task #:</p>
									<p className='font-medium'>{task.nr}</p>
								</div>

								<div className='flex justify-between'>
									<p className='text-muted-foreground'>Description:</p>
									<p className='font-medium truncate max-w-[300px]'>
										{task.description}
									</p>
								</div>

								<div className='flex justify-between'>
									<p className='text-muted-foreground'>Grid size:</p>
									<p className='font-medium'>
										{task.rows} × {task.columns}
									</p>
								</div>

								<div className='flex justify-between'>
									<p className='text-muted-foreground'>Complexity score:</p>
									<p className='font-medium'>
										{task.complexityScore.toFixed(2)}
									</p>
								</div>
							</CardContent>
						</Card>

						<div className='bg-amber-50 border border-amber-200 rounded p-3'>
							<p className='text-sm text-amber-900'>
								<b>⚠️ Warning:</b> Deleting this task will permanently remove it
								from your library. Any experiments using this task may be
								affected
							</p>
						</div>
					</div>

					<DialogFooter>
						<DialogClose asChild>
							<Button disabled={isSubmitting} variant='ghost'>
								Cancel
							</Button>
						</DialogClose>

						<Button
							disabled={isSubmitting}
							onClick={handleDeleteTask}
							variant='destructive'>
							<Trash2 />
							{isSubmitting ? 'Deleting...' : 'Delete Task'}
						</Button>
					</DialogFooter>
				</DialogContent>
			</Dialog>
		</div>
	);
}
