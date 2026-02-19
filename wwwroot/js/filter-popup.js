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
            },
            error: function () {
                alert("Error loading data");
            }
        });

    });

});
