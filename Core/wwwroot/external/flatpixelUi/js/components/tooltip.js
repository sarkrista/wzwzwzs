let activeTarget = null;

function onMouseMove(e) {
	const offset = 12;
	const rect = tooltip.getBoundingClientRect();

	let x = e.clientX + offset;
	let y = e.clientY + offset;

	if (x + rect.width > window.innerWidth) {
		x = e.clientX - rect.width - offset;
	}
	if (y + rect.height > window.innerHeight) {
		y = e.clientY - rect.height - offset;
	}

	tooltip.style.transform = `translate(${x}px, ${y}px)`;
}

document.addEventListener('mouseover', (e) => {
	const target = e.target.closest('[data-tooltip]');
	if (!target || target === activeTarget)
		return;

	activeTarget = target;
	tooltip.textContent = target.dataset.tooltip;
	tooltip.classList.add('active');
	document.addEventListener('mousemove', onMouseMove);
});

document.addEventListener('mouseout', (e) => {
	if (!activeTarget)
		return;

	if (e.relatedTarget && activeTarget.contains(e.relatedTarget))
		return;

	activeTarget = null;
	tooltip.classList.remove('active');
	document.removeEventListener('mousemove', onMouseMove);
});