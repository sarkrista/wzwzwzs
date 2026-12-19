const cursor = document.getElementById('my-cursor');

if (cursor) {
	let mouseX = 0;
	let mouseY = 0;
	let scale = 0.75;

	const updateTransform = () => {
		cursor.style.transform = `translate3d(${mouseX}px, ${mouseY}px, 0) scale(${scale})`;
	};

	document.addEventListener('mousemove', (e) => {
		mouseX = e.clientX;
		mouseY = e.clientY;
		updateTransform();
	});

	document.addEventListener('mousedown', () => {
		scale = 0.65;
		updateTransform();
	});

	document.addEventListener('mouseup', () => {
		scale = 0.75;
		updateTransform();
	});
}