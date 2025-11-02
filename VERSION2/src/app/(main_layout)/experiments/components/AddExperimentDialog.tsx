'use client';

import { useState } from 'react';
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
import { Plus } from 'lucide-react';
import type { Experiment, Researcher, Task } from '@/lib/database/models';
import { toast } from 'sonner';
import {
	Card,
	CardContent,
	CardDescription,
	CardHeader,
	CardTitle,
} from '@/components/ui/card';
import {
	Tooltip,
	TooltipContent,
	TooltipTrigger,
} from '@/components/ui/tooltip';
import { Badge } from '@/components/ui/badge';
import TaskGrid from '@/components/shared/TaskGrid';
import AddTaskDialog from '@/app/(main_layout)/tasks/components/AddTaskDialog';

interface AddExperimentDialogProps {
	researchers: Researcher[];
	tasks: Task[];
	onExperimentAdded: (newExperiment: Experiment) => void;
	// Optional controlled mode
	open?: boolean;
	onOpenChange?: (open: boolean) => void;
	hideTrigger?: boolean;
}

export default function AddExperimentDialog({
	researchers,
	tasks,
	onExperimentAdded,
	open: controlledOpen,
	onOpenChange: controlledOnOpenChange,
	hideTrigger = false,
}: AddExperimentDialogProps) {
	const [internalOpen, setInternalOpen] = useState(false);
	const [isSubmitting, setIsSubmitting] = useState(false);
	const [isCreateTaskOpen, setIsCreateTaskOpen] = useState(false);
	const [availableTasks, setAvailableTasks] = useState<Task[]>(tasks);
	const [taskSearchTerm, setTaskSearchTerm] = useState('');

	// Use controlled or uncontrolled state
	const isOpen = controlledOpen !== undefined ? controlledOpen : internalOpen;
	const setIsOpen = controlledOnOpenChange || setInternalOpen;

	// Form fields
	const [title, setTitle] = useState('');
	const [description, setDescription] = useState('');
	const [debriefingDescription, setDebriefingDescription] = useState('');
	const [searchTerm, setSearchTerm] = useState('');
	const filteredResearchers = researchers.filter(
		researcher =>
			researcher.firstName.toLowerCase().includes(searchTerm.toLowerCase()) ||
			researcher.lastName.toLowerCase().includes(searchTerm.toLowerCase())
	);
	const [createdBy, setCreatedBy] = useState('');
	const [randomizeTasks, setRandomizeTasks] = useState(false);
	const [selectedTasks, setSelectedTasks] = useState<Array<Task>>([]);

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

	async function handleAddExperiment() {
		if (!title.trim()) return toast.error('Please enter a title');
		if (!createdBy) return toast.error('Please select a researcher');

		setIsSubmitting(true);

		try {
			toast.promise(
				async () => {
					const response = await fetch('/api/experiments', {
						method: 'POST',
						headers: { 'Content-Type': 'application/json' },
						body: JSON.stringify({
							title: title.trim(),
							description: description.trim() || null,
							debriefingDescription: debriefingDescription.trim() || null,
							createdBy,
							randomizeTasks: randomizeTasks ? 1 : 0,
							isCompleted: 0,
							tasks: selectedTasks,
						}),
					});

					if (!response.ok) {
						const error = await response.json();
						throw new Error(error.error || 'Failed to create experiment');
					}

					const newExperiment = await response.json();
					onExperimentAdded(newExperiment);

					// Reset state and close dialog
					setTitle('');
					setDescription('');
					setDebriefingDescription('');
					setCreatedBy('');
					setRandomizeTasks(false);
					setIsOpen(false);
					setSelectedTasks([]);
				},
				{
					loading: 'Creating experiment...',
					success: 'Experiment created successfully!',
					error: 'An error occurred while creating the experiment',
				}
			);
		} catch (error) {
			console.error('Error creating experiment:', error);
		} finally {
			setIsSubmitting(false);
		}
	}

	return (
		<>
			{!hideTrigger && (
				<Button onClick={() => setIsOpen(true)} variant='red'>
					<Plus />
					Create experiment
				</Button>
			)}

			{/* Add experiment dialog */}
			<Dialog
				open={isOpen}
				onOpenChange={open => {
					setIsOpen(open);
					if (!open) {
						setTitle('');
						setDescription('');
						setDebriefingDescription('');
						setSearchTerm('');
						setTaskSearchTerm('');
						setCreatedBy('');
						setRandomizeTasks(false);
						setSelectedTasks([]);
					}
				}}>
				<DialogContent size='lg' className='overflow-y-auto'>
					<DialogHeader>
						<DialogTitle>Create New Experiment</DialogTitle>
						<DialogDescription>
							Set up a new experiment by entering a title and researcher.
						</DialogDescription>
					</DialogHeader>

					<form className='flex flex-col' onSubmit={e => e.preventDefault()}>
						{/* Two-column layout */}
						<div className='flex flex-row gap-6'>
							{/* Left column */}
							<div className='w-1/2 space-y-4 min-w-0'>
								{/* Title */}
								<div>
									<h2 className='text-sm font-medium'>Title*</h2>
									<Input
										value={title}
										onChange={e => setTitle(e.target.value)}
										placeholder='Enter experiment title...'
										disabled={isSubmitting}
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

								{/* Debriefing Description */}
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
											<Input
												placeholder='Search researcher...'
												value={searchTerm}
												onChange={e => setSearchTerm(e.target.value)}
												onClick={e => e.stopPropagation()}
												onKeyDown={e => e.stopPropagation()}
												className='mb-2'
											/>

											{searchTerm.length === 0 ? (
												researchers.map(researcher => (
													<SelectItem key={researcher.id} value={researcher.id}>
														{researcher.firstName} {researcher.lastName}
													</SelectItem>
												))
											) : filteredResearchers.length !== 0 ? (
												filteredResearchers.map(researcher => (
													<SelectItem key={researcher.id} value={researcher.id}>
														{researcher.firstName} {researcher.lastName}
													</SelectItem>
												))
											) : (
												<div className='px-2 py-1 text-sm text-gray-500'>
													No researchers found
												</div>
											)}
										</SelectContent>
									</Select>

									{/*TODO: implement this*/}
									{/*<AddResearcherDialog onResearcherAdded={}/>*/}
								</div>
							</div>

							{/* Right column */}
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
								onClick={handleAddExperiment}
								type='submit'
								variant='red'>
								<Plus />
								{isSubmitting ? 'Creating...' : 'Create Experiment'}
							</Button>
						</DialogFooter>
					</form>
				</DialogContent>
			</Dialog>

			{/* Task creation dialog */}
			<AddTaskDialog
				onTaskAdded={handleTaskCreated}
				open={isCreateTaskOpen}
				onOpenChange={setIsCreateTaskOpen}
				hideTrigger={true}
			/>
		</>
	);
}
