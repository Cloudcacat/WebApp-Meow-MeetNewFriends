$(document).ready(function () {
    loadActivity('Myactivity', $(".filter-tag").first()[0]);
});

function loadActivity(action, el) {
    // Set selected
    $(".filter-tag").removeClass("selected");
    $(el).addClass("selected");

    $.ajax({
        url: "/Profile/" + action,
        type: "GET",
        success: function (result) {
            $(".feed-post").html(result);
        },
        error: function () {
            alert("Error loading data");
        }
    });
}