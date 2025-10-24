'use client';

import { TaskFormData } from './types';
import TaskGridPreview from '@/components/shared/TaskGridPreview';
import { Card } from '@/components/ui/card';
import { Label } from '@/components/ui/label';
import { Badge } from '@/components/ui/badge';
import Svg from '@/components/shared/Svg';
import { Star, Check } from 'lucide-react';

interface ConfirmationStepProps {
	formData: TaskFormData;
}

export default function ConfirmationStep({ formData }: ConfirmationStepProps) {
	// Prepare preview data
	const previewData = {
		rows: formData.rows,
		columns: formData.columns,
		solutionRow: formData.solutionRow,
		solutionColumn: formData.solutionColumn,
		hexBackgroundColor: formData.hexBackgroundColor,
		description: formData.description,
		shapes: formData.shapes.map(s => ({
			id: s.id,
			data: s.data,
			rotationSpeed: s.rotationSpeed,
			rotateClockwise: s.rotateClockwise,
			useOrbit: s.useOrbit,
		})),
		solutionShapeId: formData.solutionShapeId,
		enableAnimation: formData.enableAnimation,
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
									({formData.solutionRow}, {formData.solutionColumn})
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
							<Check className='w-4 h-4 text-green-600' />
							Animation
						</h4>
						{formData.enableAnimation ? (
							<div className='space-y-2'>
								<Badge variant='default'>Enabled</Badge>
								<div className='text-xs space-y-1 mt-2'>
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
							<Badge variant='outline'>Disabled</Badge>
						)}
					</Card>
				</div>

				{/* Right: Live Preview */}
				<div>
					<Label>Final Preview</Label>
					<Card className='mt-2 p-4 bg-gray-50'>
						<TaskGridPreview data={previewData} mode='preview' showSolution />
					</Card>
					<p className='text-xs text-muted-foreground mt-2'>
						Preview showing solution shape at position ({formData.solutionRow},{' '}
						{formData.solutionColumn})
					</p>
				</div>
			</div>
		</div>
	);
}
