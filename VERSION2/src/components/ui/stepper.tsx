import { cn } from '@/lib/utils';
import { Check } from 'lucide-react';

interface Step {
	id: number;
	title: string;
	description?: string;
}

interface StepperProps {
	steps: Step[];
	currentStep: number;
	className?: string;
}

export function Stepper({ steps, currentStep, className }: StepperProps) {
	return (
		<div className={cn('w-full', className)}>
			<div className='flex items-center justify-between w-full'>
				{steps.map((step, index) => {
					const isCompleted = currentStep > step.id;
					const isCurrent = currentStep === step.id;
					const isUpcoming = currentStep < step.id;
					const isLastStep = index === steps.length - 1;

					return (
						<div
							key={step.id}
							className={cn('flex items-center', !isLastStep && 'flex-1')}>
							{/* Step Circle */}
							<div className='flex flex-col items-center relative'>
								<div
									className={cn(
										'w-10 h-10 rounded-full flex items-center justify-center border-2 transition-all duration-200',
										isCompleted && 'bg-green-500 border-green-500 text-white',
										isCurrent &&
											'bg-yellow-100 border-yellow-500 text-yellow-800',
										isUpcoming && 'bg-gray-100 border-gray-300 text-gray-500'
									)}>
									{isCompleted ? (
										<Check className='w-5 h-5' />
									) : (
										<span className='text-sm font-semibold'>{step.id}</span>
									)}
								</div>

								{/* Step Label */}
								<div className='absolute top-12 text-center w-24'>
									<p
										className={cn(
											'text-xs font-medium',
											isCurrent && 'text-yellow-800',
											isCompleted && 'text-green-700',
											isUpcoming && 'text-gray-500'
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
										currentStep > step.id ? 'bg-green-500' : 'bg-gray-300'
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
