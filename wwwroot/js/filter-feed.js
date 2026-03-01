function openPopup() {
    $("#filterPopup").fadeIn();
}

function closePopup() {
    $("#filterPopup").fadeOut();
}
function applyFilter(categories) {
    $.ajax({
        url: "/Feed/Filter",
        type: "GET",
        traditional: true,
        data: { category: categories },
        success: function (result) {
            $(".feed-post").html(result);
            closePopup();

            $(".filter-tag").removeClass("selected");
            var selectedTags = categories.map(function (cat) {
                return $(".filter-tag[data-category='" + cat + "']")
                    .addClass("selected")
                    .detach();
            });
            $(".filter").prepend(selectedTags);
            $("#categorySelect input").prop("checked", false);
            categories.forEach(function (cat) {
                $("#categorySelect input[value='" + cat + "']").prop("checked", true);
            });

        },
        error: function () {
            alert("Error loading data");
        }
    });
}

$(document).ready(function () {

    $("#applyFilter").click(function () {
        var categories = [];
        $("#categorySelect input:checked").each(function () {
            categories.push($(this).val());
        });
        applyFilter(categories);
    });

    $(".filter-tag").click(function (e) {
        e.preventDefault();
        $(this).toggleClass("selected");

        var categories = [];
        $(".filter-tag.selected").each(function () {
            categories.push($(this).data("category"));
        });
        applyFilter(categories);
    });

});