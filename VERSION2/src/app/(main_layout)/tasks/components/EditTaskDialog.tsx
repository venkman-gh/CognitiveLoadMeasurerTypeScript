'use client';

import { ArrowLeft, ArrowRight, Check } from 'lucide-react';
import { Button } from '@/components/ui/button';
import {
	Dialog,
	DialogContent,
	DialogDescription,
	DialogHeader,
	DialogTitle,
} from '@/components/ui/dialog';
import { useState, useEffect } from 'react';
import { Task } from '@/lib/database/models/task';
import { Stepper, type StepStatus } from '@/components/ui/stepper';
import GeneralInfoStep from './AddTaskSteps/GeneralInfoStep';
import ShapesStep from './AddTaskSteps/ShapesStep';
import AnimationStep from './AddTaskSteps/AnimationStep';
import ConfirmationStep from './AddTaskSteps/ConfirmationStep';
import { TaskFormData } from './AddTaskSteps/types';
import { toast } from 'sonner';

interface EditTaskDialogProps {
	task: Task;
	open: boolean;
	onOpenChange: (open: boolean) => void;
	onTaskUpdated: (updatedTask: Task) => void;
}

const STEPS = [
	{ id: 1, title: 'General Info' },
	{ id: 2, title: 'Shapes' },
	{ id: 3, title: 'Animation' },
	{ id: 4, title: 'Confirm' },
];

export default function EditTaskDialog({
	task,
	open,
	onOpenChange,
	onTaskUpdated,
}: EditTaskDialogProps) {
	const [isSubmitting, setIsSubmitting] = useState(false);
	const [currentStep, setCurrentStep] = useState(1);

	// Form data state - initialize from task
	const [formData, setFormData] = useState<TaskFormData>({
		rows: task.rows,
		columns: task.columns,
		munznerRankingCsv: task.munznerRankingCsv,
		description: task.description,
		hexBackgroundColor: task.hexBackgroundColor,
		solutionRow: task.solutionRow,
		solutionColumn: task.solutionColumn,
		shapes: [],
		solutionShapeId: '',
		enableAnimation: task.enableAnimation === 1,
	});

	// Initialize shapes when task or dialog opens
	useEffect(() => {
		if (open && task) {
			// Convert task shapes to form format (all shapes are already in task.shapes)
			const shapesFromTask = (task.shapes || []).map(shape => ({
				id: shape.id,
				shapeImageId: shape.id,
				fileName: shape.fileName,
				data: shape.data,
				rotationSpeed: shape.rotationSpeed ?? 0,
				rotateClockwise: shape.rotateClockwise === 1,
				useOrbit: shape.useOrbit === 1,
			}));

			setFormData({
				rows: task.rows,
				columns: task.columns,
				munznerRankingCsv: task.munznerRankingCsv,
				description: task.description,
				hexBackgroundColor: task.hexBackgroundColor,
				solutionRow: task.solutionRow,
				solutionColumn: task.solutionColumn,
				shapes: shapesFromTask,
				solutionShapeId: task.solutionShapeImageId,
				enableAnimation: task.enableAnimation === 1,
			});
		}
	}, [open, task]);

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

	// Check if step 2 is fully completed
	const isStep2Complete = () => {
		return formData.shapes.length >= 2 && formData.solutionShapeId !== '';
	};

	// Check if step 3 is complete
	const isStep3Complete = () => {
		if (!formData.enableAnimation) return true;

		return formData.shapes.every(
			shape =>
				shape.rotationSpeed !== undefined &&
				shape.rotateClockwise !== undefined &&
				shape.useOrbit !== undefined
		);
	};

	// Generate step statuses for the stepper
	const getStepStatuses = (): Record<number, StepStatus> => {
		const statuses: Record<number, StepStatus> = {};

		// Step 1 - always accessible when editing
		if (currentStep === 1) {
			statuses[1] = 'current';
		} else if (isStep1Complete()) {
			statuses[1] = 'completed';
		} else {
			statuses[1] = 'partial';
		}

		// Step 2 - accessible if step 1 complete
		if (currentStep === 2) {
			statuses[2] = 'current';
		} else if (!isStep1Complete()) {
			statuses[2] = 'locked';
		} else if (isStep2Complete()) {
			statuses[2] = 'completed';
		} else {
			statuses[2] = 'partial';
		}

		// Step 3 - accessible if step 2 complete
		if (currentStep === 3) {
			statuses[3] = 'current';
		} else if (!isStep2Complete()) {
			statuses[3] = 'locked';
		} else if (isStep3Complete()) {
			statuses[3] = 'completed';
		} else {
			statuses[3] = 'partial';
		}

		// Step 4 - accessible if step 3 complete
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

		setCurrentStep(prev => Math.min(prev + 1, 4));
	};

	const handleBack = () => {
		setCurrentStep(prev => Math.max(prev - 1, 1));
	};

	const handleSubmit = async () => {
		setIsSubmitting(true);
		try {
			// Call API to update task
			const response = await fetch(`/api/tasks/${task.id}`, {
				method: 'PUT',
				headers: { 'Content-Type': 'application/json' },
				body: JSON.stringify(formData),
			});

			if (!response.ok) {
				throw new Error('Failed to update task');
			}

			const updatedTask = await response.json();
			toast.success('Task updated successfully!');
			onTaskUpdated(updatedTask);
			onOpenChange(false);
			setCurrentStep(1);
		} catch (error) {
			console.error('Error updating task:', error);
			toast.error('Failed to update task');
		} finally {
			setIsSubmitting(false);
		}
	};

	const requestClose = () => {
		if (isSubmitting) return false;
		if (currentStep >= 2) {
			const confirmed = window.confirm(
				'You have unsaved changes. Are you sure you want to cancel editing?'
			);
			if (!confirmed) return false;
		}
		return true;
	};

	const handleOpenChange = (newOpen: boolean) => {
		if (!newOpen) {
			if (!requestClose()) {
				return;
			}
			setCurrentStep(1);
		}
		onOpenChange(newOpen);
	};

	return (
		<Dialog open={open} onOpenChange={handleOpenChange}>
			<DialogContent size='lg' className='max-h-[95vh] flex flex-col p-0'>
				<DialogHeader className='px-6 pt-6 pb-4'>
					<DialogTitle>Edit Task</DialogTitle>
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
								{isSubmitting ? 'Updating...' : 'Update Task'}
							</Button>
						)}
					</div>
				</div>
			</DialogContent>
		</Dialog>
	);
}
