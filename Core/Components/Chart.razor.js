window.chartFunctions = {
	initGraph: function (canvasId, initialTemps) {
		const canvas = document.getElementById(canvasId);
		if (!canvas) return;

		canvas._lastTemps = Array.isArray(initialTemps) ? initialTemps : [];

		if (!canvas._resizeObserver) {
			let lastWidth = 0;
			let lastHeight = 0;

			canvas._resizeObserver = new ResizeObserver(() => {
				const w = canvas.clientWidth;
				const h = canvas.clientHeight;
				if (w > 0 && h > 0 && (w !== lastWidth || h !== lastHeight)) {
					lastWidth = w;
					lastHeight = h;
					window.chartFunctions.drawTemperatureGraph(canvasId, canvas._lastTemps);
				}
			});
			canvas._resizeObserver.observe(canvas);
		}

		this.drawTemperatureGraph(canvasId, canvas._lastTemps);
	},

	drawTemperatureGraph: function (canvasId, temps) {
		const canvas = document.getElementById(canvasId);
		if (!canvas) return;

		if (Array.isArray(temps)) {
			canvas._lastTemps = temps;
		}
		const data = canvas._lastTemps || [];

		const width = canvas.clientWidth;
		const height = canvas.clientHeight;
		if (width === 0 || height === 0) return;

		const ctx = canvas.getContext('2d');
		const dpr = window.devicePixelRatio || 1;

		canvas.width = width * dpr;
		canvas.height = height * dpr;
		ctx.scale(dpr, dpr);

		const config = {
			padding: 40,
			colors: {
				grid: 'rgba(255, 255, 255, 0.2)',
				axis: '#acf',
				zeroLine: '#8ad',
				line: '#45a',
				pointFill: '#45a',
				pointHighlight: '#acf',
				pointStroke: '#000',
				pointHighlightStroke: '#ff0',
				text: '#fff'
			}
		};

		const graphWidth = width - config.padding * 2;
		const graphHeight = height - config.padding * 2;

		const hasData = data.length > 0;
		const minTemp = hasData ? Math.min(...data, 0) : 0;
		const maxTemp = hasData ? Math.max(...data, 0) : 30;
		const tempRange = (maxTemp - minTemp) || 1;
		const stepsCount = hasData ? Math.max(data.length - 1, 1) : 23;

		const points = hasData
			? data.map((temp, i) => ({
				x: config.padding + (i / stepsCount) * graphWidth,
				y: config.padding + ((maxTemp - temp) / tempRange) * graphHeight,
				temp,
				hour: i
			}))
			: [];

		function drawGridAndAxes() {
			const { padding, colors } = config;
			ctx.strokeStyle = colors.grid;
			ctx.lineWidth = 1;

			for (let i = 0; i <= 5; i++) {
				const y = padding + (i / 5) * graphHeight;
				ctx.beginPath();
				ctx.moveTo(padding, y);
				ctx.lineTo(width - padding, y);
				ctx.stroke();
			}

			for (let i = 0; i <= 23; i++) {
				const x = padding + (i / 23) * graphWidth;
				ctx.beginPath();
				ctx.moveTo(x, padding);
				ctx.lineTo(x, height - padding);
				ctx.stroke();
			}

			ctx.strokeStyle = colors.axis;
			ctx.lineWidth = 2;
			ctx.beginPath();
			ctx.moveTo(padding, padding);
			ctx.lineTo(padding, height - padding);
			ctx.lineTo(width - padding, height - padding);
			ctx.stroke();

			if (minTemp < 0 && maxTemp > 0) {
				const zeroY = padding + (maxTemp / tempRange) * graphHeight;
				ctx.save();
				ctx.strokeStyle = colors.zeroLine;
				ctx.lineWidth = 1;
				ctx.setLineDash([5, 5]);
				ctx.beginPath();
				ctx.moveTo(padding, zeroY);
				ctx.lineTo(width - padding, zeroY);
				ctx.stroke();
				ctx.restore();
			}
		}

		function drawData(highlightPoint) {
			if (!hasData) return;
			const { colors } = config;

			ctx.strokeStyle = colors.line;
			ctx.lineWidth = 3;
			ctx.beginPath();
			points.forEach((pt, i) => {
				if (i === 0) ctx.moveTo(pt.x, pt.y);
				else ctx.lineTo(pt.x, pt.y);
			});
			ctx.stroke();

			points.forEach(pt => {
				const isHighlighted = highlightPoint === pt;
				ctx.beginPath();
				ctx.arc(pt.x, pt.y, isHighlighted ? 6 : 4, 0, 2 * Math.PI);
				ctx.fillStyle = isHighlighted ? colors.pointHighlight : colors.pointFill;
				ctx.fill();
				ctx.lineWidth = 2;
				ctx.strokeStyle = isHighlighted ? colors.pointHighlightStroke : colors.pointStroke;
				ctx.stroke();
			});
		}

		function drawLabels() {
			const { padding, colors } = config;
			ctx.fillStyle = colors.text;
            ctx.font = "20px 'AndyBold', 'Comic Sans MS', 'Comic Sans', sans-serif";
            const totalHours = hasData ? data.length : 24;
			for (let i = 0; i < totalHours; i += 3) {
				const x = padding + (i / stepsCount) * graphWidth;
				ctx.fillText(`${i}:00`, x - 10, height - padding + 22);
			}

            ctx.font = "16px 'AndyBold', 'Comic Sans MS', 'Comic Sans', sans-serif";
			ctx.fillText(`${maxTemp}°`, 5, padding + 5);
			ctx.fillText(`${minTemp}°`, 5, height - padding);
		}

		function render(highlightPoint = null) {
			ctx.clearRect(0, 0, width, height);
			drawGridAndAxes();
			drawData(highlightPoint);
			drawLabels();
		}

		render();

		const tooltip = getOrCreateTooltip(canvas);
		let activePoint = null;

		canvas.onmousemove = function (e) {
			if (!hasData) return;

			const rect = canvas.getBoundingClientRect();
			const mouseX = e.clientX - rect.left;
			const mouseY = e.clientY - rect.top;

			let nearest = null;
			let minDist = 15;

			for (const pt of points) {
				const dist = Math.hypot(pt.x - mouseX, pt.y - mouseY);
				if (dist < minDist) {
					minDist = dist;
					nearest = pt;
				}
			}

			if (nearest) {
				tooltip.style.display = 'block';
				tooltip.textContent = `${nearest.hour}:00 — ${nearest.temp}°C`;
				tooltip.style.left = `${e.pageX + 12}px`;
				tooltip.style.top = `${e.pageY + 12}px`;
			} else {
				tooltip.style.display = 'none';
			}

			if (activePoint !== nearest) {
				activePoint = nearest;
				render(activePoint);
			}
		};

		canvas.onmouseleave = function () {
			tooltip.style.display = 'none';
			if (activePoint !== null) {
				activePoint = null;
				render(null);
			}
		};
	},

	destroyGraph: function (canvasId) {
		const canvas = document.getElementById(canvasId);
		if (!canvas) return;

		if (canvas._resizeObserver) {
			canvas._resizeObserver.disconnect();
			canvas._resizeObserver = null;
		}
		if (canvas.tooltipDiv) {
			canvas.tooltipDiv.remove();
			canvas.tooltipDiv = null;
		}
	}
};

function getOrCreateTooltip(canvas) {
	if (canvas.tooltipDiv)
		return canvas.tooltipDiv;

	const tooltip = document.createElement('div');
	tooltip.classList.add('pixel-corners');
	Object.assign(tooltip.style, {
		position: 'absolute',
		background: '#a47',
		color: '#fff',
		padding: '6px 10px',
		fontSize: '24px',
		pointerEvents: 'none',
		display: 'none',
		zIndex: '10000'
	});

	document.body.appendChild(tooltip);
	canvas.tooltipDiv = tooltip;
	return tooltip;
}