async function goread(event, noticard, url) {
    event.preventDefault();
    
    fetch(`/Notifications/Read?id=${noticard}`); // 👈 no await, fire and forget
    const card = document.getElementById("noti-" + noticard);
    if (card) {
        card.classList.remove("unread");
        card.classList.add("read");
    }
    window.location.href = url; // navigate immediately
}