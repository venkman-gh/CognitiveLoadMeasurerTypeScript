'use client';

import { Button } from '@/components/ui/button';
import {
	Dialog,
	DialogClose,
	DialogContent,
	DialogDescription,
	DialogFooter,
	DialogHeader,
	DialogTitle,
} from '@/components/ui/dialog';
import {
	decodeSvgData,
	encodeSvgData,
	formatDate,
	isValidSvg,
} from '@/lib/utils';
import { Save } from 'lucide-react';
import type { ShapeImage } from '@/lib/database/models';
import SvgPreview from '@/components/shared/SvgPreview';
import { useState, useEffect } from 'react';
import { toast } from 'sonner';
import { Input } from '@/components/ui/input';
import SvgCodeEditor from '@/components/shared/SvgCodeEditor';

interface EditShapeDialogProps {
	shape: ShapeImage | null;
	open: boolean;
	onOpenChange: (open: boolean) => void;
	onShapeUpdated: () => void;
}

export default function EditShapeDialog({
	shape,
	open,
	onOpenChange,
	onShapeUpdated,
}: EditShapeDialogProps) {
	const [isSubmitting, setIsSubmitting] = useState(false);
	const [fileName, setFileName] = useState('');
	const [svgContent, setSvgContent] = useState('');

	// Update form fields when shape changes
	useEffect(() => {
		if (shape) {
			setFileName(shape.fileName);
			setSvgContent(decodeSvgData(shape.data));
		}
	}, [shape]);

	const isValidSvgContent = isValidSvg(svgContent);

	async function handleEditShape() {
		if (!shape) return;
		if (!fileName.trim()) return toast.error('Please enter a filename');
		if (!isValidSvgContent)
			return toast.error('Please enter valid SVG content');

		setIsSubmitting(true);

		try {
			const response = await fetch(`/api/shapes/${shape.id}`, {
				method: 'PATCH',
				headers: { 'Content-Type': 'application/json' },
				body: JSON.stringify({
					fileName: fileName.trim(),
					data: svgContent,
				}),
			});

			if (!response.ok) {
				const error = await response.json();
				throw new Error(error.error || 'Failed to update shape');
			}

			toast.success('Shape updated successfully');
			onShapeUpdated();
			onOpenChange(false);
		} catch (error) {
			console.error('Error updating shape:', error);
			toast.error('Failed to update shape');
		} finally {
			setIsSubmitting(false);
		}
	}

	if (!shape) return null;

	return (
		<Dialog open={open} onOpenChange={onOpenChange}>
			<DialogContent>
				<DialogHeader>
					<DialogTitle>Edit shape</DialogTitle>
					<DialogDescription>Shape: {shape.fileName}</DialogDescription>
				</DialogHeader>

				<form className='space-y-4' onSubmit={e => e.preventDefault()}>
					{/* Filename */}
					<div>
						<h2 className='text-sm font-medium'>Filename*</h2>
						<Input
							value={fileName}
							onChange={e => setFileName(e.target.value)}
							placeholder='Enter filename...'
							disabled={isSubmitting}
							className={!fileName.trim() ? 'border-red-300' : ''}
						/>
					</div>

					{/* Details */}
					<div>
						<p className='text-sm'>
							<b>Created:</b> {formatDate(shape.createdAt)}
						</p>
						<p className='text-sm'>
							<b>Updated:</b> {formatDate(shape.updateAt)}
						</p>
					</div>

					{/* SVG Input */}
					<div>
						<div className='flex items-center justify-between mb-2'>
							<h2 className='text-sm font-medium'>SVG Content</h2>

							{isValidSvgContent ? (
								<span className='text-xs text-green-600 bg-green-50 px-2 py-1 rounded'>
									✓ Valid SVG
								</span>
							) : (
								<span className='text-xs text-red-600 bg-red-50 px-2 py-1 rounded'>
									⚠ Invalid SVG
								</span>
							)}
						</div>
						<SvgCodeEditor
							value={svgContent}
							onChange={setSvgContent}
							placeholder='<svg>...</svg>'
							isValid={isValidSvgContent}
						/>
					</div>

					{/* SVG Preview */}
					<div>
						<h2 className='text-sm font-medium'>Live Preview</h2>
						{isValidSvgContent ? (
							<SvgPreview
								data={encodeSvgData(svgContent)}
								height='h-48'
								className='h-48'
							/>
						) : (
							<div className='h-48 flex items-center justify-center bg-gray-50 rounded border'>
								<div className='text-center'>
									<div className='text-2xl mb-2'>⚠️</div>
									<div className='text-sm text-gray-500'>
										Invalid SVG content
									</div>
									<div className='text-xs text-gray-400'>
										Fix the SVG syntax to see preview
									</div>
								</div>
							</div>
						)}
					</div>

					<DialogFooter>
						<DialogClose asChild>
							<Button disabled={isSubmitting} variant='ghost'>
								Cancel
							</Button>
						</DialogClose>

						<Button
							disabled={isSubmitting}
							variant='green'
							type='submit'
							onClick={handleEditShape}>
							<Save />
							{isSubmitting ? 'Saving...' : 'Save changes'}
						</Button>
					</DialogFooter>
				</form>
			</DialogContent>
		</Dialog>
	);
}
