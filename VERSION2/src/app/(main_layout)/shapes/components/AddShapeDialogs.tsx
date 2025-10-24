'use client';

import {useState} from 'react';
import {Button} from '@/components/ui/button';
import {Input} from '@/components/ui/input';
import {
    Dialog,
    DialogClose,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from '@/components/ui/dialog';
import {encodeSvgData, isValidSvg} from '@/lib/utils';
import {Download, Plus} from 'lucide-react';
import type {ShapeImage} from '@/lib/database/models';
import SvgPreview from '@/components/shared/SvgPreview';
import SvgCodeEditor from '@/components/shared/SvgCodeEditor';
import {toast} from 'sonner';

interface AddShapeDialogsProps {
    onShapeAdded: (newShape: ShapeImage) => void;
}

export default function AddShapeDialogs({onShapeAdded}: AddShapeDialogsProps) {
    const [isImportOpen, setIsImportOpen] = useState(false);
    const [isCreateOpen, setIsCreateOpen] = useState(false);
    const [isSubmitting, setIsSubmitting] = useState(false);

    // Form fields
    const [fileName, setFileName] = useState('');
    const [svgContent, setSvgContent] = useState('');
    const isValidSvgContent = isValidSvg(svgContent);

    // Read SVG file and place contents in state
    function handleReadFile(file: File) {
        const reader = new FileReader();

        reader.onload = async event => {
            const svgData = event.target?.result as string;

            setFileName(file.name.replace('.svg', ''));
            setSvgContent(svgData);
        };

        reader.readAsText(file);
    }

    // Add SVG to db
    async function handleAddShape() {
        if (!fileName.trim()) return toast.error('Please enter a filename');
        if (!isValidSvgContent) return toast.error('Please enter valid SVG content');

        setIsSubmitting(true);

        try {
            toast.promise(
                async () => {
                    const response = await fetch('/api/shapes', {
                        method: 'POST',
                        headers: {'Content-Type': 'application/json'},
                        body: JSON.stringify({
                            fileName: fileName.trim(),
                            data: svgContent,
                        }),
                    });

                    if (!response.ok) {
                        const error = await response.json();
                        throw new Error(error.error || 'Failed to import shape');
                    }

                    const newShape = await response.json();
                    onShapeAdded(newShape);

                    // Reset state and close dialog
                    setFileName('');
                    setSvgContent('');
                    setIsImportOpen(false);
                    setIsCreateOpen(false);
                },
                {
                    loading: 'Adding shape...',
                    success: 'Shape added successfully!',
                    error: 'An error occurred while trying to add the shape',
                }
            );
        } catch (error) {
            console.error('Error adding shape:', error);
        } finally {
            setIsSubmitting(false);
        }
    }

    return (
        <div className='flex space-x-2'>
            <Button
                onClick={() => setIsImportOpen(true)}
                variant='outline'>
                <Download/>
                Import shape
            </Button>

            <Button
                onClick={() => setIsCreateOpen(true)}
                variant='green'>
                <Plus/>
                Create shape
            </Button>

            {/* Import Shape Dialog */}
            <Dialog open={isImportOpen} onOpenChange={setIsImportOpen}>
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>Import shape</DialogTitle>
                        <DialogDescription>
                            Select an SVG file from your computer.
                        </DialogDescription>
                    </DialogHeader>

                    {/* File input */}
                    <div className='space-y-4'>
                        <h2 className='text-sm font-medium'>Choose SVG file</h2>
                        <Input
                            type='file'
                            accept='.svg'
                            disabled={isSubmitting}
                            onChange={e => {
                                const file = e.target.files?.[0];
                                if (!file) return;
                                handleReadFile(file);
                            }}
                        />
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
                            onClick={handleAddShape}
                            variant='green'>
                            <Plus/>
                            {isSubmitting ? 'Adding...' : 'Add shape'}
                        </Button>
                    </DialogFooter>
                </DialogContent>
            </Dialog>

            {/* Create Shape Dialog */}
            <Dialog open={isCreateOpen} onOpenChange={setIsCreateOpen}>
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>Create new shape</DialogTitle>
                        <DialogDescription>Define a new SVG shape by providing its XML source code.</DialogDescription>
                    </DialogHeader>

                    <form
                        className='space-y-4'
                        onSubmit={e => e.preventDefault()}>
                        {/* File name */}
                        <div>
                            <h2 className='text-sm font-medium'>Filename</h2>
                            <Input
                                onChange={e => setFileName(e.target.value)}
                                placeholder='Enter shape name...'
                            />
                        </div>

                        {/* SVG input */}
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
                                placeholder={`<svg width="100" height="100" xmlns="http://www.w3.org/2000/svg">\n  <circle cx="50" cy="50" r="40" stroke="black" stroke-width="3" fill="red" />\n</svg>`}
                                isValid={isValidSvgContent}
                            />
                        </div>

                        {/* SVG preview */}
                        <div>
                            <h2 className='text-sm font-medium'>Preview</h2>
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
                                onClick={handleAddShape}
                                type='submit'
                                variant='green'>
                                <Plus/>
                                {isSubmitting ? 'Adding...' : 'Add shape'}
                            </Button>
                        </DialogFooter>
                    </form>
                </DialogContent>
            </Dialog>
        </div>
    );
}
