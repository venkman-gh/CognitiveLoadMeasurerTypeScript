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
import { Pencil, Save, Trash2, Upload } from 'lucide-react';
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
    const [isSubmitting, setIsSubmitting] = useState(false);

    // Form fields
    const [fileName, setFileName] = useState(shape.fileName);
    const [svgContent, setSvgContent] = useState(decodeSvgData(shape.data));
    const isValidSvgContent = isValidSvg(svgContent);

    function handleDownloadShape(){
        const blob = new Blob([svgContent.trim()], {type: 'image/svg+xml'})
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');

        a.href = url;
        a.download = `${shape.fileName || 'shape'}.svg`;
        document.body.appendChild(a);
        a.click();

        document.body.removeChild(a);
        URL.revokeObjectURL(url);
    }

    async function handleEditShape() {
        if (!fileName.trim()) return toast.error('Please enter a filename');
        if (!isValidSvgContent) return toast.error('Please enter valid SVG content');

        setIsSubmitting(true);

        try {
            toast.promise(
                async () => {
                    const response = await fetch(`/api/shapes/${shape.id}`, {
                        method: 'PATCH',
                        headers: {'Content-Type': 'application/json'},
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
            {/* Export button */}
            <Tooltip>
                <TooltipTrigger asChild>
                    <Button
                        variant='ghost'
                        size='sm'
                        onClick={handleDownloadShape}>
                        <Upload/>
                    </Button>
                </TooltipTrigger>
                <TooltipContent>
                    <p>Export shape</p>
                </TooltipContent>
            </Tooltip>

            {/* Edit button */}
            <Tooltip>
                <TooltipTrigger asChild>
                    <Button
                        variant='ghost'
                        size='sm'
                        onClick={() => setIsEditOpen(true)}>
                        <Pencil/>
                    </Button>
                </TooltipTrigger>
                <TooltipContent>
                    <p>Edit shape</p>
                </TooltipContent>
            </Tooltip>

            {/* Delete button */}
            <Tooltip>
                <TooltipTrigger asChild>
                    <Button
                        className='text-red-600 hover:text-red-700 hover:bg-red-50'
                        variant='ghost'
                        size='sm'
                        onClick={() => setIsDeleteOpen(true)}>
                        <Trash2/>
                    </Button>
                </TooltipTrigger>
                <TooltipContent>
                    <p>Delete shape</p>
                </TooltipContent>
            </Tooltip>

            {/* Edit Dialog */}
            <Dialog
                open={isEditOpen}
                onOpenChange={(open) => {
                    setIsEditOpen(open)
                    if (!open) {
                        // setFileName('')
                        // setSvgContent('')
                    }
                }}>
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>Edit shape</DialogTitle>
                        <DialogDescription>Shape: {shape.fileName}</DialogDescription>
                    </DialogHeader>

                    <form
                        className='space-y-4'
                        onSubmit={(e) => e.preventDefault()}>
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
                                <Button
                                    disabled={isSubmitting}
                                    variant='ghost'>
                                    Cancel
                                </Button>
                            </DialogClose>

                            <Button
                                disabled={isSubmitting}
                                variant='green'
                                type='submit'
                                onClick={handleEditShape}>
                                <Save/>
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
                        <DialogTitle>Delete shape</DialogTitle>
                        <DialogDescription>
                            Are you sure you want to delete this shape?
                            This action cannot be undone.
                        </DialogDescription>
                    </DialogHeader>

                    <SvgPreview data={shape.data}/>

                    <div className='bg-amber-50 border border-amber-200 rounded p-3'>
                        <p className='text-sm text-amber-900'>
                            <b>⚠️ Warning:</b>{' '}
                            Deleting this shape will permanently remove it from your
                            library. Any tasks using this shape may be affected.
                        </p>
                    </div>

                    <DialogFooter>
                        <DialogClose asChild>
                            <Button
                                disabled={isSubmitting}
                                variant='ghost'>
                                Cancel
                            </Button>
                        </DialogClose>

                        <Button
                            disabled={isSubmitting}
                            onClick={handleDeleteShape}
                            variant='destructive'>
                            <Trash2/>
                            {isSubmitting ? 'Deleting...' : 'Confirm deletion'}
                        </Button>
                    </DialogFooter>
                </DialogContent>
            </Dialog>
        </div>
    );
}
