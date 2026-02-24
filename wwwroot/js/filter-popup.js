function openPopup() {
    $("#filterPopup").fadeIn();
}

function closePopup() {
    $("#filterPopup").fadeOut();

}

$(document).ready(function () {

    $("#applyFilter").click(function () {

        var categories = [];

        $("#categorySelect input:checked").each(function () {
            categories.push($(this).val());
        });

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
                    return $("#tag-" + cat).addClass("selected").detach();
                });

                $(".filter").prepend(selectedTags);
            },
            error: function () {
                alert("Error loading data");
            }
        });

    });

});
