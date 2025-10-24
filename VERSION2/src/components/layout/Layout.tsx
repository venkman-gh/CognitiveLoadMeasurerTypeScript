'use client';

import { useState } from 'react';
import { Header } from '@/components/layout/Header';
import { Sidebar, MobileSidebar } from '@/components/layout/Sidebar';

interface LayoutProps {
	children: React.ReactNode;
}

export function Layout({ children }: LayoutProps) {
	const [sidebarOpen, setSidebarOpen] = useState(false);

	return (
		<div className='h-screen flex flex-col bg-background'>
			<Header onMenuClick={() => setSidebarOpen(true)} />

			<div className='flex flex-1 overflow-hidden'>
				{/* Desktop Sidebar */}
				<aside className='hidden lg:flex lg:w-64 lg:flex-col lg:border-r lg:bg-background'>
					<div className='flex-1 p-6 overflow-y-auto'>
						<Sidebar />
					</div>
				</aside>

				{/* Mobile Sidebar */}
				<MobileSidebar
					open={sidebarOpen}
					onClose={() => setSidebarOpen(false)}
				/>

				{/* Main Content */}
				<main className='flex-1 p-6 overflow-y-auto'>
					<div className='p-6'>{children}</div>
				</main>
			</div>
		</div>
	);
}
