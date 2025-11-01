'use client';

import { Plus, ArrowLeft, ArrowRight, Check } from 'lucide-react';
import { Button } from '@/components/ui/button';
import {
	Dialog,
	DialogContent,
	DialogDescription,
	DialogHeader,
	DialogTitle,
} from '@/components/ui/dialog';
import { useState } from 'react';
import { Task } from '@/lib/database/models/task';
import { Stepper, type StepStatus } from '@/components/ui/stepper';
import GeneralInfoStep from './AddTaskSteps/GeneralInfoStep';
import ShapesStep from './AddTaskSteps/ShapesStep';
import AnimationStep from './AddTaskSteps/AnimationStep';
import ConfirmationStep from './AddTaskSteps/ConfirmationStep';
import { TaskFormData } from './AddTaskSteps/types';
import { toast } from 'sonner';

interface AddTaskDialogProps {
	onTaskAdded: (newTask: Task) => void;
	// Optional controlled mode
	open?: boolean;
	onOpenChange?: (open: boolean) => void;
	hideTrigger?: boolean;
}

const STEPS = [
	{ id: 1, title: 'General Info' },
	{ id: 2, title: 'Shapes' },
	{ id: 3, title: 'Animation' },
	{ id: 4, title: 'Confirm' },
];

export default function AddTaskDialog({
	onTaskAdded,
	open: controlledOpen,
	onOpenChange: controlledOnOpenChange,
	hideTrigger = false,
}: AddTaskDialogProps) {
	const [internalOpen, setInternalOpen] = useState(false);
	const [isSubmitting, setIsSubmitting] = useState(false);
	const [currentStep, setCurrentStep] = useState(1);
	const [visitedSteps, setVisitedSteps] = useState<Set<number>>(new Set([1]));

	// Use controlled or uncontrolled state
	const isCreateOpen =
		controlledOpen !== undefined ? controlledOpen : internalOpen;
	const setIsCreateOpen = controlledOnOpenChange || setInternalOpen;

	// Form data state
	const [formData, setFormData] = useState<TaskFormData>({
		// Step 1: General Info
		rows: 5,
		columns: 5,
		munznerRankingCsv: '',
		description: '',
		hexBackgroundColor: '#FFFFFF',
		solutionRow: 2,
		solutionColumn: 2,

		// Step 2: Shapes
		shapes: [],
		solutionShapeId: '',

		// Step 3: Animation (optional)
		enableAnimation: false,
	});

	const updateFormData = (updates: Partial<TaskFormData>) => {
		setFormData(prev => ({ ...prev, ...updates }));
	};

	// Check if step 1 is fully completed
	const isStep1Complete = () => {
		return (
			formData.description.trim() !== '' &&
			formData.munznerRankingCsv.trim() !== '' &&
			formData.rows > 0 &&
			formData.columns > 0
		);
	};

	// Check if step 1 has any data
	const isStep1Partial = () => {
		return (
			formData.description.trim() !== '' ||
			formData.munznerRankingCsv.trim() !== '' ||
			formData.rows !== 5 ||
			formData.columns !== 5 ||
			formData.hexBackgroundColor !== '#FFFFFF'
		);
	};

	// Check if step 2 is fully completed
	const isStep2Complete = () => {
		return formData.shapes.length >= 2 && formData.solutionShapeId !== '';
	};

	// Check if step 2 has any data
	const isStep2Partial = () => {
		return formData.shapes.length > 0;
	};

	// Check if step 3 is complete
	// Step 3 is only complete if the user has visited it AND:
	// - Animation is disabled (nothing to configure), OR
	// - All shapes have animation configured
	const isStep3Complete = () => {
		// Must have visited step 3 to mark it complete
		if (!visitedSteps.has(3)) return false;

		// If animation is disabled, step 3 is complete (nothing to configure)
		if (!formData.enableAnimation) return true;

		// If animation is enabled, check all shapes have animation properties
		return formData.shapes.every(
			shape =>
				shape.rotationSpeed !== undefined &&
				shape.rotateClockwise !== undefined &&
				shape.useOrbit !== undefined
		);
	};

	// Check if step 3 has any data
	const isStep3Partial = () => {
		return formData.enableAnimation;
	};

	// Generate step statuses for the stepper
	const getStepStatuses = (): Record<number, StepStatus> => {
		const statuses: Record<number, StepStatus> = {};

		// Step 1
		if (currentStep === 1) {
			statuses[1] = 'current';
		} else if (isStep1Complete()) {
			statuses[1] = 'completed';
		} else if (isStep1Partial()) {
			statuses[1] = 'partial';
		}

		// Step 2
		if (currentStep === 2) {
			statuses[2] = 'current';
		} else if (!isStep1Complete()) {
			statuses[2] = 'locked';
		} else if (isStep2Complete()) {
			statuses[2] = 'completed';
		} else if (isStep2Partial()) {
			statuses[2] = 'partial';
		}

		// Step 3
		if (currentStep === 3) {
			statuses[3] = 'current';
		} else if (!isStep2Complete()) {
			statuses[3] = 'locked';
		} else if (isStep3Complete()) {
			statuses[3] = 'completed';
		} else if (isStep3Partial()) {
			statuses[3] = 'partial';
		}

		// Step 4
		if (currentStep === 4) {
			statuses[4] = 'current';
		} else if (!isStep3Complete()) {
			statuses[4] = 'locked';
		} else {
			statuses[4] = 'upcoming';
		}

		return statuses;
	};

	// Handle step click for navigation
	const handleStepClick = (stepId: number) => {
		const statuses = getStepStatuses();
		const targetStatus = statuses[stepId];

		// Don't allow navigation to locked steps
		if (targetStatus === 'locked') {
			if (stepId === 2 && !isStep1Complete()) {
				toast.error('Please complete Step 1 before proceeding to Step 2');
			} else if (stepId === 3 && !isStep2Complete()) {
				toast.error('Please complete Step 2 before proceeding to Step 3');
			} else if (stepId === 4 && !isStep3Complete()) {
				toast.error('Please complete Step 3 before proceeding to Step 4');
			}
			return;
		}

		setCurrentStep(stepId);
		setVisitedSteps(prev => new Set(prev).add(stepId));
	};

	const canProceedToStep2 = () => {
		return isStep1Complete();
	};

	const canProceedToStep3 = () => {
		return isStep2Complete();
	};

	const canProceedToStep4 = () => {
		return isStep3Complete();
	};

	const handleNext = () => {
		if (currentStep === 1 && !canProceedToStep2()) {
			toast.error('Please fill in all required fields');
			return;
		}
		if (currentStep === 2 && !canProceedToStep3()) {
			toast.error('Please add at least 2 shapes and select a solution shape');
			return;
		}
		if (currentStep === 3 && !canProceedToStep4()) {
			toast.error('Please configure animation settings for all shapes');
			return;
		}

		const nextStep = Math.min(currentStep + 1, 4);
		setCurrentStep(nextStep);
		setVisitedSteps(prev => new Set(prev).add(nextStep));
	};

	const handleBack = () => {
		setCurrentStep(prev => Math.max(prev - 1, 1));
	};

	const handleSubmit = async () => {
		setIsSubmitting(true);
		try {
			// Call API to create task
			const response = await fetch('/api/tasks', {
				method: 'POST',
				headers: { 'Content-Type': 'application/json' },
				body: JSON.stringify(formData),
			});

			if (!response.ok) {
				throw new Error('Failed to create task');
			}

			const newTask = await response.json();
			toast.success('Task created successfully!');
			onTaskAdded(newTask);
			setIsCreateOpen(false);
			resetForm();
		} catch (error) {
			console.error('Error creating task:', error);
			toast.error('Failed to create task');
		} finally {
			setIsSubmitting(false);
		}
	};

	const resetForm = () => {
		setCurrentStep(1);
		setVisitedSteps(new Set([1]));
		setFormData({
			rows: 5,
			columns: 5,
			munznerRankingCsv: '',
			description: '',
			hexBackgroundColor: '#FFFFFF',
			solutionRow: 2,
			solutionColumn: 2,
			shapes: [],
			solutionShapeId: '',
			enableAnimation: false,
		});
	};

	const requestClose = () => {
		// If user is beyond step 1, confirm before discarding
		if (isSubmitting) return false;
		if (currentStep >= 2) {
			const confirmed = window.confirm(
				'You have unsaved changes. Are you sure you want to cancel task creation?'
			);
			if (!confirmed) return false;
		}

		return true;
	};

	const handleOpenChange = (open: boolean) => {
		// When attempting to close (open === false), confirm if necessary
		if (!open) {
			if (!requestClose()) {
				// Prevent close
				return;
			}
			resetForm();
		}

		setIsCreateOpen(open);
	};

	return (
		<>
			{!hideTrigger && (
				<Button
					onClick={() => setIsCreateOpen(true)}
					className='bg-yellow-100 text-yellow-800 hover:bg-yellow-200 hover:text-yellow-800'>
					<Plus className='h-4 w-4' />
					Create task
				</Button>
			)}

			{/* Multi-step Create Task Dialog */}
			<Dialog open={isCreateOpen} onOpenChange={handleOpenChange}>
				<DialogContent size='lg' className='max-h-[95vh] flex flex-col p-0'>
					<DialogHeader className='px-6 pt-6 pb-4'>
						<DialogTitle>Create New Task</DialogTitle>
						<DialogDescription>
							Step {currentStep} of 4: {STEPS[currentStep - 1].title}
						</DialogDescription>
					</DialogHeader>

					{/* Progress Stepper */}
					<div className='pb-6'>
						<Stepper
							steps={STEPS}
							currentStep={currentStep}
							stepStatuses={getStepStatuses()}
							onStepClick={handleStepClick}
							className='px-12'
						/>
					</div>

					{/* Step Content */}
					<div className='flex-1 overflow-y-auto px-6 pb-6'>
						{currentStep === 1 && (
							<GeneralInfoStep
								formData={formData}
								updateFormData={updateFormData}
							/>
						)}
						{currentStep === 2 && (
							<ShapesStep formData={formData} updateFormData={updateFormData} />
						)}
						{currentStep === 3 && (
							<AnimationStep
								formData={formData}
								updateFormData={updateFormData}
							/>
						)}
						{currentStep === 4 && <ConfirmationStep formData={formData} />}
					</div>

					{/* Footer with navigation */}
					<div className='px-6 py-4 border-t flex items-center justify-between bg-gray-50'>
						<Button
							variant='outline'
							onClick={() => {
								if (requestClose()) {
									handleOpenChange(false);
								}
							}}
							disabled={isSubmitting}>
							Cancel
						</Button>

						<div className='flex gap-2'>
							<Button
								variant='ghost'
								onClick={handleBack}
								disabled={currentStep === 1 || isSubmitting}>
								<ArrowLeft className='w-4 h-4 mr-2' />
								Back
							</Button>

							{currentStep < 4 ? (
								<Button variant='yellow' onClick={handleNext}>
									Next
									<ArrowRight className='w-4 h-4 ml-2' />
								</Button>
							) : (
								<Button
									variant='yellow'
									onClick={handleSubmit}
									disabled={isSubmitting}>
									<Check className='w-4 h-4 mr-2' />
									{isSubmitting ? 'Creating...' : 'Create Task'}
								</Button>
							)}
						</div>
					</div>
				</DialogContent>
			</Dialog>
		</>
	);
}
