'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Textarea } from '@/components/ui/textarea';
import {
	Dialog,
	DialogClose,
	DialogContent,
	DialogDescription,
	DialogFooter,
	DialogHeader,
	DialogTitle,
} from '@/components/ui/dialog';
import { Label } from '@/components/ui/label';
import {
	Select,
	SelectContent,
	SelectItem,
	SelectTrigger,
	SelectValue,
} from '@/components/ui/select';
import { Checkbox } from '@/components/ui/checkbox';
import { Pencil, Trash2, Eye, Play, BarChart3, Save, Plus } from 'lucide-react';
import {
	Tooltip,
	TooltipContent,
	TooltipTrigger,
} from '@/components/ui/tooltip';
import type { Experiment, Researcher, Task } from '@/lib/database/models';
import { toast } from 'sonner';
import { formatDate } from '@/lib/utils';
import {
	Card,
	CardContent,
	CardDescription,
	CardHeader,
	CardTitle,
} from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import TaskGrid from '@/components/shared/TaskGrid';
import AddTaskDialog from '@/app/(main_layout)/tasks/components/AddTaskDialog';

interface ExperimentActionDialogsProps {
	experiment: Experiment;
	researchers: Researcher[];
	tasks: Task[];
	onExperimentUpdated: (updatedExperiment: Experiment) => void;
	onExperimentDeleted: (deletedExperiment: Experiment) => void;
}

export default function ExperimentActionDialogs({
	experiment,
	researchers,
	tasks,
	onExperimentUpdated,
	onExperimentDeleted,
}: ExperimentActionDialogsProps) {
	const router = useRouter();
	const [isViewOpen, setIsViewOpen] = useState(false);
	const [isEditOpen, setIsEditOpen] = useState(false);
	const [isDeleteOpen, setIsDeleteOpen] = useState(false);
	const [isSubmitting, setIsSubmitting] = useState(false);
	const [isCreateTaskOpen, setIsCreateTaskOpen] = useState(false);
	const [availableTasks, setAvailableTasks] = useState<Task[]>(tasks);
	const [taskSearchTerm, setTaskSearchTerm] = useState('');

	// Form fields
	const [title, setTitle] = useState(experiment.title);
	const [description, setDescription] = useState(experiment.description || '');
	const [debriefingDescription, setDebriefingDescription] = useState(
		experiment.debriefingDescription || ''
	);
	const [createdBy, setCreatedBy] = useState(experiment.createdBy);
	const [randomizeTasks, setRandomizeTasks] = useState(
		Boolean(experiment.randomizeTasks)
	);
	const [selectedTasks, setSelectedTasks] = useState<Task[]>([]);
	const [isCompleted, setIsCompleted] = useState(
		Boolean(experiment.isCompleted)
	);

	function toggleTaskSelection(task: Task) {
		setSelectedTasks(prev => {
			const exists = prev.some(t => t.id === task.id);

			if (exists) {
				return prev.filter(t => t.id !== task.id);
			}

			return [...prev, task];
		});
	}

	// Filter tasks based on search term
	const filteredTasks = availableTasks.filter(
		task =>
			task.nr.toLowerCase().includes(taskSearchTerm.toLowerCase()) ||
			task.description.toLowerCase().includes(taskSearchTerm.toLowerCase())
	);

	const handleTaskCreated = (newTask: Task) => {
		// Add the newly created task to available tasks
		setAvailableTasks(prev => [...prev, newTask]);
		// Automatically select the newly created task
		setSelectedTasks(prev => [...prev, newTask]);
	};

	useEffect(() => {
		(async () => {
			try {
				// Get all task ID's assigned to this experiment
				const response = await fetch(`/api/experiments/${experiment.id}/tasks`);
				const taskIds: string[] = await response.json();
				const fullTask = await Promise.all(
					taskIds.map(async id => {
						const r = await fetch(`/api/tasks/${id}`);
						return await r.json();
					})
				);
				setSelectedTasks(fullTask);
			} catch (err) {
				console.error('Error loading assigned tasks for experiment: ', err);
			}
		})();
	}, [experiment.id]);

	async function handleEditExperiment() {
		if (!title.trim()) return toast.error('Please enter a title');
		if (!createdBy) return toast.error('Please select a researcher');

		setIsSubmitting(true);

		try {
			toast.promise(
				async () => {
					const response = await fetch(`/api/experiments/${experiment.id}`, {
						method: 'PATCH',
						headers: { 'Content-Type': 'application/json' },
						body: JSON.stringify({
							title: title.trim(),
							description: description.trim(),
							debriefingDescription: debriefingDescription.trim(),
							createdBy,
							randomizeTasks,
							isCompleted,
							tasks: selectedTasks,
						}),
					});

					if (!response.ok) {
						const error = await response.json();
						throw new Error(error.error || 'Failed to update experiment');
					}

					const updatedExperiment = await response.json();
					onExperimentUpdated(updatedExperiment);
					setIsEditOpen(false);
				},
				{
					loading: 'Updating experiment...',
					success: 'Experiment updated successfully',
					error: 'Failed to update experiment',
				}
			);
		} catch (error) {
			console.error('Error updating experiment:', error);
		} finally {
			setIsSubmitting(false);
		}
	}

	async function handleDeleteExperiment() {
		setIsSubmitting(true);

		try {
			toast.promise(
				async () => {
					const response = await fetch(`/api/experiments/${experiment.id}`, {
						method: 'DELETE',
					});

					if (!response.ok) {
						const error = await response.json();
						throw new Error(error.error || 'Failed to delete experiment');
					}

					onExperimentDeleted(experiment);
					setIsDeleteOpen(false);
				},
				{
					loading: 'Deleting experiment...',
					success: 'Experiment deleted successfully',
					error: 'Failed to delete experiment',
				}
			);
		} catch (error) {
			console.error('Error deleting experiment:', error);
		} finally {
			setIsSubmitting(false);
		}
	}

	function handlePlayClick() {
		// Navigate to experiment execution page
		router.push(`/experiments/${experiment.id}/execute`);
	}

	function handleStatsClick() {
		// TODO: implement statistics functionality
		toast.info('Statistics functionality will be implemented');
	}

	return (
		<div className='flex space-x-1'>
			{/* View Button */}
			<Tooltip>
				<TooltipTrigger asChild>
					<Button variant='ghost' size='sm' onClick={() => setIsViewOpen(true)}>
						<Eye />
					</Button>
				</TooltipTrigger>
				<TooltipContent>
					<p>View experiment details</p>
				</TooltipContent>
			</Tooltip>

			{/* Edit Button */}
			<Tooltip>
				<TooltipTrigger asChild>
					<Button variant='ghost' size='sm' onClick={() => setIsEditOpen(true)}>
						<Pencil />
					</Button>
				</TooltipTrigger>
				<TooltipContent>
					<p>Edit experiment</p>
				</TooltipContent>
			</Tooltip>

			{/* Play/Stats Button */}
			<Tooltip>
				<TooltipTrigger asChild>
					<Button
						className={
							experiment.isCompleted ? 'text-blue-600' : 'text-green-600'
						}
						variant='ghost'
						size='sm'
						onClick={() =>
							experiment.isCompleted ? handleStatsClick() : handlePlayClick()
						}>
						{experiment.isCompleted ? <BarChart3 /> : <Play />}
					</Button>
				</TooltipTrigger>
				<TooltipContent>
					{experiment.isCompleted ? (
						<p>View experiment stats</p>
					) : (
						<p>Start experiment</p>
					)}
				</TooltipContent>
			</Tooltip>

			{/* Delete Button */}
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
					<p>Delete experiment</p>
				</TooltipContent>
			</Tooltip>

			{/* View Dialog */}
			<Dialog open={isViewOpen} onOpenChange={setIsViewOpen}>
				<DialogContent>
					<DialogHeader>
						<DialogTitle>{experiment.title}</DialogTitle>
						<DialogDescription>Experiment Details</DialogDescription>
					</DialogHeader>

					<div className='space-y-4'>
						<div>
							<h2 className='text-sm font-medium'>Description</h2>
							<p className='text-sm text-muted-foreground'>
								{experiment.description || 'No description provided'}
							</p>
						</div>

						<div>
							<h2 className='text-sm font-medium'>Debriefing Description</h2>
							<p className='text-sm text-muted-foreground'>
								{experiment.debriefingDescription ||
									'No debriefing description provided'}
							</p>
						</div>

						<div className='grid grid-cols-3'>
							<div>
								<h2 className='text-sm font-medium'>Researcher</h2>
								<p className='text-sm text-muted-foreground'>
									{experiment.researcher?.firstName ?? ''}{' '}
									{experiment.researcher?.lastName ?? ''}
								</p>
							</div>

							<div>
								<h2 className='text-sm font-medium'>Status</h2>
								<p className='text-sm text-muted-foreground'>
									{experiment.isCompleted ? 'Completed' : 'Active'}
								</p>
							</div>

							<div>
								<h2 className='text-sm font-medium'>Randomize Tasks</h2>
								<p className='text-sm text-muted-foreground'>
									{experiment.randomizeTasks ? 'Yes' : 'No'}
								</p>
							</div>
						</div>

						<div className='grid grid-cols-3'>
							<div>
								<h2 className='text-sm font-medium'>Participants</h2>
								<p className='text-sm text-muted-foreground'>
									{experiment.participantCount}
								</p>
							</div>

							<div>
								<h2 className='text-sm font-medium'>Tasks</h2>
								<p className='text-sm text-muted-foreground'>
									{experiment.taskCount}
								</p>
							</div>

							<div>
								<h2 className='text-sm font-medium'>Grid complexity</h2>
								<p className='text-sm text-muted-foreground'>
									{experiment.gridComplexityBaselineSize}
								</p>
							</div>
						</div>

						<div>
							<h2 className='text-sm font-medium'>Created at</h2>
							<p className='text-sm text-muted-foreground'>
								{formatDate(experiment.createdAt)}
							</p>
						</div>
					</div>

					<DialogFooter>
						<DialogClose asChild>
							<Button disabled={isSubmitting} variant='ghost'>
								Close
							</Button>
						</DialogClose>
					</DialogFooter>
				</DialogContent>
			</Dialog>

			{/* Edit Dialog */}
			<Dialog
				open={isEditOpen}
				onOpenChange={open => {
					setIsEditOpen(open);
					if (!open) {
						setTitle(experiment.title);
						setDescription(experiment.description || '');
						setDebriefingDescription(experiment.debriefingDescription || '');
						setCreatedBy(experiment.createdBy);
						setRandomizeTasks(Boolean(experiment.randomizeTasks));
						setTaskSearchTerm('');
						// TODO: need to collect the assigned tasks to reset it again. Experiment does not contain a tasks attribute, have to get tasks from linking table
						//setSelectedTasks(experiment)
						setIsCompleted(Boolean(experiment.isCompleted));
					}
				}}>
				<DialogContent size='lg' className='overflow-y-auto'>
					<DialogHeader>
						<DialogTitle>Edit experiment</DialogTitle>
						<DialogDescription>Update experiment details</DialogDescription>
					</DialogHeader>

					<form className='space-y-4' onSubmit={e => e.preventDefault()}>
						{/*Two-column layout*/}
						<div className='flex flex-row gap-6'>
							{/*Left column*/}
							<div className='w-1/2 space-y-4 min-w-0'>
								{/* Title */}
								<div>
									<h2 className='text-sm font-medium'>Title*</h2>
									<Input
										value={title}
										onChange={e => setTitle(e.target.value)}
										placeholder='Enter experiment title...'
										disabled={isSubmitting}
										className={!title.trim() ? 'border-red-300' : ''}
									/>
								</div>

								{/* Description */}
								<div>
									<h2 className='text-sm font-medium'>Description</h2>
									<Textarea
										value={description}
										onChange={e => setDescription(e.target.value)}
										placeholder='Enter experiment description...'
										disabled={isSubmitting}
										rows={3}
									/>
								</div>

								{/* Debriefing description */}
								<div>
									<h2 className='text-sm font-medium'>
										Debriefing description
									</h2>
									<Textarea
										value={debriefingDescription}
										onChange={e => setDebriefingDescription(e.target.value)}
										placeholder='Enter debriefing description...'
										disabled={isSubmitting}
										rows={3}
									/>
								</div>

								{/* Researcher */}
								<div>
									<h2 className='text-sm font-medium'>Researcher*</h2>
									<Select
										value={createdBy}
										onValueChange={setCreatedBy}
										disabled={isSubmitting}>
										<SelectTrigger>
											<SelectValue placeholder='Select a researcher' />
										</SelectTrigger>

										<SelectContent className='p-2'>
											{researchers.map(researcher => (
												<SelectItem key={researcher.id} value={researcher.id}>
													{researcher.firstName} {researcher.lastName}
												</SelectItem>
											))}
										</SelectContent>
									</Select>

									{/*TODO: implement this*/}
									{/*<AddResearcherDialog onResearcherAdded={}/>*/}
								</div>

								{/* Is Completed */}
								<div className='flex items-center space-x-2'>
									<Checkbox
										id='edit-isCompleted'
										checked={isCompleted}
										onCheckedChange={checked =>
											setIsCompleted(checked as boolean)
										}
										disabled={isSubmitting}
									/>
									<Label
										htmlFor='edit-isCompleted'
										className='text-sm font-medium'>
										Mark as completed
									</Label>
								</div>
							</div>

							{/*Right column*/}
							<div className='w-1/2 space-y-4 min-w-0'>
								{/* Header: title + randomize toggle */}
								<div className='flex items-center justify-between'>
									<h2 className='text-sm font-medium'>Select Tasks</h2>

									<div className='flex items-center space-x-2'>
										<Label
											htmlFor='randomizeTasks'
											className='text-sm font-medium'>
											Randomize task order
										</Label>
										<Checkbox
											id='randomizeTasks'
											checked={randomizeTasks}
											onCheckedChange={checked =>
												setRandomizeTasks(checked as boolean)
											}
											disabled={isSubmitting}
										/>
									</div>
								</div>

								{/* Create task button */}
								<Button
									variant='outline'
									className='w-full'
									onClick={() => setIsCreateTaskOpen(true)}
									disabled={isSubmitting}>
									<Plus className='w-4 h-4 mr-2' />
									Create New Task
								</Button>

								{/* Task search input */}
								<div>
									<Input
										placeholder='Search tasks...'
										value={taskSearchTerm}
										onChange={e => setTaskSearchTerm(e.target.value)}
										className='w-full'
									/>
								</div>

								{/* Tasks selection */}
								<div className='grid gap-6 grid-cols-3 max-h-[60vh] overflow-y-auto pb-6'>
									{filteredTasks.length === 0 ? (
										<div className='col-span-3 text-center text-muted-foreground py-8'>
											{taskSearchTerm
												? `No tasks found matching "${taskSearchTerm}"`
												: 'No tasks available'}
										</div>
									) : (
										filteredTasks.map(task => {
											const selected = selectedTasks.some(
												t => t.id === task.id
											);

											return (
												<Card
													key={task.id}
													role='button'
													aria-pressed={selected}
													className={`overflow-hidden cursor-pointer ${
														selected ? 'bg-gray-200' : ''
													}`}
													onClick={() =>
														!isSubmitting && toggleTaskSelection(task)
													}>
													<CardHeader>
														<div className='flex items-start justify-between'>
															<div>
                                                                <CardTitle className='text-lg line-clamp-2 min-h-[56px]'>
                                                                    {task.description}
                                                                </CardTitle>
															</div>

															<Tooltip>
																<TooltipTrigger asChild>
																	<Badge variant='outline'>
																		{task.complexityScore.toFixed(2)}
																	</Badge>
																</TooltipTrigger>
																<TooltipContent>
																	Complexity score
																</TooltipContent>
															</Tooltip>
														</div>
													</CardHeader>

													<CardContent className='space-y-4 flex-1 overflow-hidden'>
														{/* Task Preview */}
														<div className='flex justify-center h-28'>
															<TaskGrid
																task={task}
																mode='preview'
																showSolution={true}
																interactive={false}
																className='w-full h-full'
															/>
														</div>

														{/* Task Info */}
														<div className='grid grid-cols-2 gap-4 text-sm'>
															<div>
																<h2 className='text-muted-foreground'>
																	Grid Size
																</h2>
																<p className='font-medium'>
																	{task.rows}×{task.columns}
																</p>
															</div>

															<div>
																<h2 className='text-muted-foreground'>
																	Solution
																</h2>
																<p className='font-medium'>
																	{task.solutionRow}, {task.solutionColumn}
																</p>
															</div>

															<div>
																<h2 className='text-muted-foreground'>
																	Ranking
																</h2>
																<p className='font-medium'>
																	{task.munznerRankingCsv}
																</p>
															</div>

															<div>
																<div className='text-muted-foreground'>
																	Animation
																</div>
																<div className='font-medium'>
																	{task.enableAnimation ? 'Yes' : 'No'}
																</div>
															</div>
														</div>
													</CardContent>
												</Card>
											);
										})
									)}
								</div>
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
								onClick={handleEditExperiment}
								type='submit'
								variant='red'>
								<Save />
								{isSubmitting ? 'Saving...' : 'Save changes'}
							</Button>
						</DialogFooter>
					</form>
				</DialogContent>
			</Dialog>

			{/* Delete Dialog */}
			<Dialog open={isDeleteOpen} onOpenChange={setIsDeleteOpen}>
				<DialogContent>
					<DialogHeader>
						<DialogTitle>Delete experiment</DialogTitle>
						<DialogDescription>
							Are you sure you want to delete this experiment? This action
							cannot be undone.
						</DialogDescription>
					</DialogHeader>

					<div className='bg-amber-50 border border-amber-200 rounded p-3'>
						<p className='text-sm text-amber-900'>
							<b>⚠️ Warning:</b> Deleting this experiment will permanently
							remove it from your library.
						</p>
					</div>

					<DialogFooter>
						<DialogClose asChild>
							<Button disabled={isSubmitting} variant='ghost'>
								Cancel
							</Button>
						</DialogClose>

						<Button
							disabled={isSubmitting}
							onClick={handleDeleteExperiment}
							variant='destructive'>
							<Trash2 />
							{isSubmitting ? 'Deleting...' : 'Delete Experiment'}
						</Button>
					</DialogFooter>
				</DialogContent>
			</Dialog>

			{/* Task creation dialog */}
			<AddTaskDialog
				onTaskAdded={handleTaskCreated}
				open={isCreateTaskOpen}
				onOpenChange={setIsCreateTaskOpen}
				hideTrigger={true}
			/>
		</div>
	);
}
