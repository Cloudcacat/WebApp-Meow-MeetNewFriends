async function readall(event) {
    try {
        const response = await fetch(`/Notifications/ReadAll`, { method: 'POST' });
        if (!response.ok) throw new Error('Failed to mark all as read');

        // Update all unread cards in the UI
        document.querySelectorAll('.card-post.unread').forEach(card => {
            card.classList.remove('unread');
            card.classList.add('read');
        });
    } catch (err) {
        console.error('ReadAll failed:', err);
    }
}

async function goread(event, noticard, url) {
    event.preventDefault();

    try {
        const response = await fetch(`/Notifications/Read?id=${noticard}`, { method: 'POST' });
        if (!response.ok) throw new Error('Failed to mark as read');

        const card = document.getElementById('noti-' + noticard);
        if (card) {
            card.classList.remove('unread');
            card.classList.add('read');
        }
    } catch (err) {
        console.error('Read failed:', err);
    } finally {
        window.location.href = url; // navigate regardless, but after fetch settles
    }
}