const form = document.querySelector('#scan');
const image = form.querySelector('#image');

image.addEventListener('invalid', event => {
    event.preventDefault();
    window.alert('Select a JPEG or PNG image before checking your item.');
});

form.addEventListener('submit', async event => {
    event.preventDefault();
    const button = form.querySelector('button');
    const status = form.querySelector('[role=status]');
    button.disabled = true;
    status.textContent = 'Analysing your photo…';
    try {
        const response = await fetch(form.action, { method: 'POST', body: new FormData(form) });
        if (response.status === 401) {
            window.alert('Your session has expired or is invalid. Sign in to continue scanning.');
            location.assign('/account/sign-in');
        } else if (response.ok && response.headers.get('Location')) {
            location.assign(response.headers.get('Location'));
        } else if (response.status === 429) {
            window.alert('Another scan is running. Try again shortly.');
        } else if (response.status === 413) {
            window.alert('Image too large. Choose a photo up to 5 MB.');
        } else {
            const error = await response.json().catch(() => null);
            window.alert(error?.message || 'Check your file and try again.');
        }
    } catch {
        window.alert('Connection lost. Check your scan history before retrying.');
    } finally {
        status.textContent = '';
        button.disabled = false;
    }
});
