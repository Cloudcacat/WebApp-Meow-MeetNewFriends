function loadActivity(action, element) {
    document.querySelectorAll(".filter-tag").forEach(function (tag) {
        tag.classList.remove("selected");
    });
    if (element) element.classList.add("selected");

    var xhr = new XMLHttpRequest();
    xhr.open("GET", "/Profile/LoadActivities?type=" + action, true);
    xhr.withCredentials = true; 
    xhr.onreadystatechange = function () {
        if (xhr.readyState === 4) {
            if (xhr.status === 200) {
                document.querySelector(".feed-post").innerHTML = xhr.responseText;
                window.history.pushState({}, "", "/Profile?type=" + action);
            } else {
                alert("Error loading data: " + xhr.status); 
            }
        }
    };
    xhr.send();
}

document.addEventListener("DOMContentLoaded", function () {
    const params = new URLSearchParams(window.location.search);
    const type = params.get("type") ?? "Myactivity";
    const tag = document.getElementById(type);
    loadActivity(type, tag);
});