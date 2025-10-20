'use client';

import { decodeSvgData } from '@/lib/utils';

interface SvgPreviewProps {
	data: string;
	alt?: string;
	height?: string;
	className?: string;
}

/**
 * Reusable SVG preview component that renders SVG data as an img element
 * with proper sizing and consistent styling across the application.
 */
export default function SvgPreview({
	data,
	alt = 'Shape preview',
	height = 'h-32',
	className = '',
}: SvgPreviewProps) {
	const svgString = decodeSvgData(data);
	const svgDataUrl = `data:image/svg+xml;base64,${btoa(svgString)}`;

	return (
		<div
			className={`w-full ${height} flex items-center justify-center bg-gray-50 rounded border ${className}`}>
			<img
				src={svgDataUrl}
				alt={alt}
				className='max-w-full max-h-full object-contain'
				style={{ maxWidth: '100%', maxHeight: '100%' }}
			/>
		</div>
	);
}
