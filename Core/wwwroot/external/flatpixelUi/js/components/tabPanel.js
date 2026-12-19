function activateTab(tab) {
	const group = tab.closest('.fpx-tab-group');
	if (!group)
		return;

	const groupId = group.dataset.tabGroup;
	const target = tab.dataset.tab;

	document.querySelectorAll(`.fpx-tab-content[data-tab-group="${groupId}"]`)
		.forEach(content => content.classList.add('hidden'));

	const activeContent = document.querySelector(
		`.fpx-tab-content[data-tab-group="${groupId}"][data-tab-content="${target}"]`
	);
	if (activeContent) {
		activeContent.classList.remove('hidden');
	}

	group.querySelectorAll('.fpx-tab')
		.forEach(t => t.classList.remove('active'));
	tab.classList.add('active');
}

document.addEventListener('click', (e) => {
	const tab = e.target.closest('.fpx-tab');
	if (tab) {
		activateTab(tab);
	}
});

document.querySelectorAll('.fpx-tab-group').forEach(group => {
	const firstTab = group.querySelector('.fpx-tab.active') || group.querySelector('.fpx-tab');
	if (firstTab) {
		activateTab(firstTab);
	}
});