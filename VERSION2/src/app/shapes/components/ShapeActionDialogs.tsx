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
import { Pencil, Trash2 } from 'lucide-react';
import type { ShapeImage } from '@/lib/database/models';
import SvgPreview from '@/components/shared/SvgPreview';
import {
	Tooltip,
	TooltipContent,
	TooltipTrigger,
} from '@/components/ui/tooltip';
import { useState } from 'react';
import { toast } from 'sonner';
import { Input } from '@/components/ui/input';
import SvgCodeEditor from '@/components/shared/SvgCodeEditor';

interface ShapeActionDialogProps {
	shape: ShapeImage;
	onShapeUpdated: (updatedShape: ShapeImage) => void;
	onShapeDeleted: (deletedShape: ShapeImage) => void;
}

export default function ShapeActionDialogs({
	shape,
	onShapeUpdated,
	onShapeDeleted,
}: ShapeActionDialogProps) {
	const [isEditOpen, setIsEditOpen] = useState(false);
	const [isDeleteOpen, setIsDeleteOpen] = useState(false);

	const [fileName, setFileName] = useState(shape.fileName);
	const [svgContent, setSvgContent] = useState(decodeSvgData(shape.data));
	const isValidSvgContent = isValidSvg(svgContent);

	const [isSubmitting, setIsSubmitting] = useState(false);

	async function handleEditShape() {
		if (!fileName.trim()) return toast.error('Please enter a filename');

		if (!isValidSvgContent)
			return toast.error('Please enter valid SVG content');

		setIsSubmitting(true);

		try {
			toast.promise(
				async () => {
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

					const updatedShape = await response.json();
					onShapeUpdated(updatedShape);
					setIsEditOpen(false);

					console.log('Shape updated successfully');
				},
				{
					loading: 'Updating shape...',
					success: 'Shape updated successfully',
					error: 'Failed to update shape',
				}
			);
		} catch (error) {
			console.error('Error updating shape:', error);
		} finally {
			setIsSubmitting(false);
		}
	}

	async function handleDeleteShape() {
		console.log('Deleting shape with id:', shape.id);

		setIsSubmitting(true);

		try {
			toast.promise(
				async () => {
					const response = await fetch(`/api/shapes/${shape.id}`, {
						method: 'DELETE',
					});

					if (!response.ok) {
						const error = await response.json();
						throw new Error(error.error || 'Failed to delete shape');
					}

					onShapeDeleted(shape);
					setIsDeleteOpen(false);

					console.log('Shape deleted successfully');
				},
				{
					loading: 'Deleting shape...',
					success: 'Shape deleted successfully',
					error: 'Failed to delete shape',
				}
			);
		} catch (error) {
			console.error('Error deleting shape:', error);
		} finally {
			setIsSubmitting(false);
		}
	}

	return (
		<div className='space-x-2'>
			<Tooltip>
				<TooltipTrigger asChild>
					<Button variant='ghost' size='sm' onClick={() => setIsEditOpen(true)}>
						<Pencil className='h-4 w-4' />
					</Button>
				</TooltipTrigger>
				<TooltipContent>
					<p>Edit this shape</p>
				</TooltipContent>
			</Tooltip>

			<Tooltip>
				<TooltipTrigger asChild>
					<Button
						variant='ghost'
						size='sm'
						onClick={() => setIsDeleteOpen(true)}>
						<Trash2 className='h-4 w-4' />
					</Button>
				</TooltipTrigger>
				<TooltipContent>
					<p>Delete this shape</p>
				</TooltipContent>
			</Tooltip>

			{/* Edit Shape Dialog */}
			<Dialog open={isEditOpen} onOpenChange={setIsEditOpen}>
				<DialogContent>
					<DialogHeader>
						<DialogTitle>Edit shape</DialogTitle>
						<DialogDescription>Shape: {shape.fileName}</DialogDescription>
					</DialogHeader>

					<div className='space-y-4'>
						{/* Filename input */}
						<div>
							<h2 className='text-sm font-medium'>Filename</h2>
							<Input
								value={fileName}
								onChange={e => setFileName(e.target.value)}
								placeholder='Enter filename...'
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
							{/* TODO: This always says "Invalid Date" */}
						</div>

						{/* SVG Editor */}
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

						{/* Live Preview */}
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
					</div>

					<DialogFooter>
						<DialogClose asChild>
							<Button disabled={isSubmitting} variant='outline'>
								Cancel
							</Button>
						</DialogClose>

						<Button disabled={isSubmitting} onClick={handleEditShape}>
							<Pencil className='h-4 w-4' />
							{isSubmitting ? 'Updating...' : 'Confirm edits'}
						</Button>
					</DialogFooter>
				</DialogContent>
			</Dialog>

			{/* Delete Shape Dialog */}
			<Dialog open={isDeleteOpen} onOpenChange={setIsDeleteOpen}>
				<DialogContent>
					<DialogHeader>
						<DialogTitle>Delete shape</DialogTitle>
						<DialogDescription>Shape: {shape.fileName}</DialogDescription>
					</DialogHeader>

					<SvgPreview data={shape.data} />

					<DialogFooter>
						<DialogClose asChild>
							<Button disabled={isSubmitting} variant='outline'>
								Cancel
							</Button>
						</DialogClose>

						<Button
							disabled={isSubmitting}
							onClick={handleDeleteShape}
							variant='destructive'>
							<Trash2 className='h-4 w-4' />
							{isSubmitting ? 'Deleting...' : 'Confirm deletion'}
						</Button>
					</DialogFooter>
				</DialogContent>
			</Dialog>
		</div>
	);
}
