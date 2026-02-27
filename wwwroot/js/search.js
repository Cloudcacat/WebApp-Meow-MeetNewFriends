$(document).ready(function () {

    $("#search-input").on("keypress", function (event) {
        if (event.key === "Enter") {
            event.preventDefault();

            var search = $(this).val(); 
            $.ajax({
                url: "/Feed/Search",
                type: "GET",
                data: { search_input: search }, 
                success: function (result) {
                    $(".feed-post").html(result);
                },
                error: function () {
                    alert("Error loading data");
                }
            });
        }
    });

});