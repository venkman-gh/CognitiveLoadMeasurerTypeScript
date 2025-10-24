import type { Metadata } from 'next';
import '../globals.css';
import { Layout } from '@/components/layout/Layout';
import { TooltipProvider } from '@/components/ui/tooltip';
import { Toaster } from 'sonner';

export const metadata: Metadata = {
	title: 'Cognitive Load Measurer',
	description: 'Research tool for cognitive load testing with visual stimuli',
};

export default function RootLayout({
	children,
}: Readonly<{
	children: React.ReactNode;
}>) {
	return (
		<TooltipProvider>
			<Layout>{children}</Layout>
			<Toaster />
		</TooltipProvider>
	);
}
