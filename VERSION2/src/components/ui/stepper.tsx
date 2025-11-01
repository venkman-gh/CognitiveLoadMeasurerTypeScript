import { cn } from '@/lib/utils';
import { Check } from 'lucide-react';

interface Step {
	id: number;
	title: string;
	description?: string;
}

export type StepStatus =
	| 'completed'
	| 'partial'
	| 'current'
	| 'upcoming'
	| 'locked';

interface StepperProps {
	steps: Step[];
	currentStep: number;
	stepStatuses?: Record<number, StepStatus>; // Map of step id to status
	onStepClick?: (stepId: number) => void;
	className?: string;
}

export function Stepper({
	steps,
	currentStep,
	stepStatuses,
	onStepClick,
	className,
}: StepperProps) {
	const getStepStatus = (stepId: number): StepStatus => {
		// If custom status provided, use it
		if (stepStatuses?.[stepId]) {
			return stepStatuses[stepId];
		}

		// Default behavior
		if (currentStep > stepId) return 'completed';
		if (currentStep === stepId) return 'current';
		return 'upcoming';
	};

	const isStepClickable = (stepId: number, status: StepStatus): boolean => {
		// Can't click locked steps
		if (status === 'locked') return false;
		// Can click completed, partial, or current steps
		if (status === 'completed' || status === 'partial' || status === 'current')
			return true;
		// Can't click upcoming steps
		return false;
	};

	return (
		<div className={cn('w-full', className)}>
			<div className='flex items-center justify-between w-full'>
				{steps.map((step, index) => {
					const status = getStepStatus(step.id);
					const isCompleted = status === 'completed';
					const isPartial = status === 'partial';
					const isCurrent = status === 'current';
					const isUpcoming = status === 'upcoming';
					const isLocked = status === 'locked';
					const isLastStep = index === steps.length - 1;
					const clickable = onStepClick && isStepClickable(step.id, status);

					return (
						<div
							key={step.id}
							className={cn('flex items-center', !isLastStep && 'flex-1')}>
							{/* Step Circle */}
							<div className='flex flex-col items-center relative'>
								<button
									type='button'
									disabled={!clickable}
									onClick={() => clickable && onStepClick?.(step.id)}
									className={cn(
										'w-10 h-10 rounded-full flex items-center justify-center border-2 transition-all duration-200',
										clickable && 'cursor-pointer hover:scale-110',
										!clickable && 'cursor-not-allowed',
										isCompleted && 'bg-green-500 border-green-500 text-white',
										isPartial &&
											'bg-yellow-500 border-yellow-500 text-white ring-2 ring-yellow-200',
										isCurrent &&
											'bg-white border-yellow-500 text-yellow-800 ring-2 ring-yellow-300',
										isUpcoming && 'bg-gray-100 border-gray-300 text-gray-500',
										isLocked && 'bg-gray-50 border-gray-200 text-gray-400'
									)}>
									{isCompleted ? (
										<Check className='w-5 h-5' />
									) : isPartial ? (
										<div className='w-5 h-5 flex items-center justify-center'>
											<div className='w-2 h-2 bg-white rounded-full' />
										</div>
									) : (
										<span className='text-sm font-semibold'>{step.id}</span>
									)}
								</button>

								{/* Step Label */}
								<div className='absolute top-12 text-center w-24'>
									<p
										className={cn(
											'text-xs font-medium',
											isCurrent && 'text-yellow-800 font-semibold',
											isCompleted && 'text-green-700',
											isPartial && 'text-yellow-700',
											isUpcoming && 'text-gray-500',
											isLocked && 'text-gray-400'
										)}>
										{step.title}
									</p>
								</div>
							</div>

							{/* Connecting Line */}
							{index < steps.length - 1 && (
								<div
									className={cn(
										'flex-1 h-0.5 mx-2 transition-all duration-200',
										isCompleted && 'bg-green-500',
										isPartial && 'bg-yellow-500',
										(isUpcoming || isCurrent || isLocked) && 'bg-gray-300'
									)}
								/>
							)}
						</div>
					);
				})}
			</div>
		</div>
	);
}
