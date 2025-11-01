'use client';

import CodeMirror from '@uiw/react-codemirror';
import { xml } from '@codemirror/lang-xml';
import { oneDark } from '@codemirror/theme-one-dark';
import { EditorView } from '@codemirror/view';

interface SvgCodeEditorProps {
	value: string;
	onChange: (value: string) => void;
	className?: string;
	placeholder?: string;
	isValid?: boolean;
	theme?: 'light' | 'dark';
}

export default function SvgCodeEditor({
	value,
	onChange,
	className = '',
	placeholder,
	theme = 'light',
}: SvgCodeEditorProps) {
	const extensions = [
		xml(),
		EditorView.theme({
			'&': {
				fontSize: '14px',
			},
			'.cm-content': {
				padding: '12px',
				minHeight: '200px',
			},
			'.cm-focused': {
				outline: 'none',
			},
			'.cm-editor': {
				borderRadius: '6px',
			},
			'.cm-scroller': {
                overflow: 'auto',
                maxHeight: '200px',
                fontFamily:
					'ui-monospace, SFMono-Regular, "SF Mono", Consolas, "Liberation Mono", Menlo, monospace',
			},
		}),
		EditorView.lineWrapping,
	];

	return (
		<div className={`${className}`}>
			<CodeMirror
				value={value}
				onChange={val => onChange(val)}
				extensions={extensions}
				theme={theme === 'dark' ? oneDark : 'light'}
				placeholder={placeholder}
				basicSetup={{
					lineNumbers: true,
					foldGutter: true,
					dropCursor: false,
					allowMultipleSelections: false,
					indentOnInput: true,
					bracketMatching: true,
					closeBrackets: true,
					autocompletion: true,
					highlightSelectionMatches: false,
				}}
			/>
		</div>
	);
}
