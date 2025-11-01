'use client';

import { TaskFormData } from './types';
import TaskGrid from '@/components/shared/TaskGrid';
import { Card } from '@/components/ui/card';
import { Label } from '@/components/ui/label';
import { Badge } from '@/components/ui/badge';
import Svg from '@/components/shared/Svg';
import { Star, Check } from 'lucide-react';

interface ConfirmationStepProps {
	formData: TaskFormData;
}

export default function ConfirmationStep({ formData }: ConfirmationStepProps) {
	// Build a minimal Task object for preview
	const taskPreview = {
		id: 'preview',
		nr: 'preview',
		description: formData.description,
		hexBackgroundColor: formData.hexBackgroundColor,
		rows: formData.rows,
		columns: formData.columns,
		solutionRow: formData.solutionRow ?? 0,
		solutionColumn: formData.solutionColumn ?? 0,
		gridComplexityBaselineSize: 100,
		munznerRankingCsv: '',
		solutionShapeImageId: formData.solutionShapeId ?? '',
		enableAnimation: formData.enableAnimation ? 1 : 0,
		complexityScore: 0,
		createdAt: '',
		updateAt: '',
		shapes: formData.shapes.map(s => ({
			id: s.id,
			fileName: s.fileName || '',
			fileExtension: 'svg',
			data: s.data,
			createdAt: '',
			updateAt: '',
			rotationSpeed: s.rotationSpeed ?? 0,
			rotateClockwise: s.rotateClockwise ? 1 : 0,
			useOrbit: s.useOrbit ? 1 : 0,
		})),
	};

	return (
		<div className='space-y-6'>
			{/* Summary Header */}
			<div className='text-center'>
				<h3 className='text-lg font-semibold'>Review Your Task</h3>
				<p className='text-sm text-muted-foreground'>
					Please review the task details before creating
				</p>
			</div>

			<div className='grid grid-cols-2 gap-6'>
				{/* Left: Task Details */}
				<div className='space-y-4'>
					{/* General Info */}
					<Card className='p-4'>
						<h4 className='font-medium mb-3 flex items-center gap-2'>
							<Check className='w-4 h-4 text-green-600' />
							General Information
						</h4>
						<dl className='space-y-2 text-sm'>
							<div className='flex justify-between'>
								<dt className='text-muted-foreground'>Description:</dt>
								<dd className='font-medium text-right max-w-[200px] truncate'>
									{formData.description}
								</dd>
							</div>
							<div className='flex justify-between'>
								<dt className='text-muted-foreground'>Grid Size:</dt>
								<dd className='font-medium'>
									{formData.rows} × {formData.columns}
								</dd>
							</div>
							<div className='flex justify-between'>
								<dt className='text-muted-foreground'>Solution Position:</dt>
								<dd className='font-medium'>
									({(formData.solutionRow ?? 0) + 1},{' '}
									{(formData.solutionColumn ?? 0) + 1})
								</dd>
							</div>
							<div className='flex justify-between items-center'>
								<dt className='text-muted-foreground'>Background:</dt>
								<dd className='flex items-center gap-2'>
									<div
										className='w-4 h-4 rounded border'
										style={{ backgroundColor: formData.hexBackgroundColor }}
									/>
									<span className='font-medium'>
										{formData.hexBackgroundColor}
									</span>
								</dd>
							</div>
							<div className='flex justify-between'>
								<dt className='text-muted-foreground'>Munzner Ranking:</dt>
								<dd className='font-medium text-right max-w-[200px] truncate'>
									{formData.munznerRankingCsv}
								</dd>
							</div>
						</dl>
					</Card>

					{/* Shapes Info */}
					<Card className='p-4'>
						<h4 className='font-medium mb-3 flex items-center gap-2'>
							<Check className='w-4 h-4 text-green-600' />
							Shapes ({formData.shapes.length})
						</h4>
						<div className='space-y-2'>
							{formData.shapes.map(shape => (
								<div
									key={shape.id}
									className='flex items-center gap-2 p-2 border rounded'>
									<div className='w-8 h-8 border rounded bg-white flex items-center justify-center'>
										<Svg data={shape.data} className='w-6 h-6' />
									</div>
									<span className='text-sm flex-1'>{shape.fileName}</span>
									{shape.id === formData.solutionShapeId && (
										<Badge variant='default' className='text-xs'>
											<Star className='w-3 h-3 mr-1 fill-white' />
											Solution
										</Badge>
									)}
								</div>
							))}
						</div>
					</Card>

					{/* Animation Info */}
					<Card className='p-4'>
						<h4 className='font-medium mb-3 flex items-center gap-2'>
							<Check
								className={`w-4 h-4 ${
									formData.enableAnimation ? 'text-green-600' : 'text-gray-400'
								}`}
							/>
							Animation
							{!formData.enableAnimation && (
								<span className='text-xs text-muted-foreground font-normal ml-1'>
									(disabled)
								</span>
							)}
						</h4>
						{formData.enableAnimation ? (
							<div className='space-y-2'>
								<div className='text-xs space-y-1'>
									{formData.shapes.map(shape => (
										<div key={shape.id} className='flex justify-between'>
											<span className='text-muted-foreground'>
												{shape.fileName}:
											</span>
											<span>
												{shape.rotationSpeed}°/s,{' '}
												{shape.rotateClockwise ? 'CW' : 'CCW'},{' '}
												{shape.useOrbit ? 'Orbit' : 'Rotate'}
											</span>
										</div>
									))}
								</div>
							</div>
						) : (
							<p className='text-sm text-muted-foreground'>
								No animation configured for this task
							</p>
						)}
					</Card>
				</div>

				{/* Right: Live Preview */}
				<div>
					<Label>Final Preview</Label>
					<Card className='mt-2 p-4 bg-gray-50'>
						<TaskGrid
							task={taskPreview}
							mode='preview'
							showSolution
							animated={formData.enableAnimation}
						/>
					</Card>
					<p className='text-xs text-muted-foreground mt-2'>
						Preview showing solution shape at position (
						{(formData.solutionRow ?? 0) + 1},{' '}
						{(formData.solutionColumn ?? 0) + 1})
						{formData.enableAnimation && ' with animation'}
					</p>
				</div>
			</div>
		</div>
	);
}
