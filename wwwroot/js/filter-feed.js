function openPopup() {
    document.getElementById("filterPopup").style.display = "flex";
}

function closePopup() {
    document.getElementById("filterPopup").style.display = "none";
}

function applyFilter(categories) {

    var xhr = new XMLHttpRequest();

    var params = "";
    categories.forEach(function (cat, index) {
        params += "category=" + encodeURIComponent(cat);
        if (index < categories.length - 1) {
            params += "&";
        }
    });

    xhr.open("GET", "/Feed/Filter?" + params, true);
    xhr.onreadystatechange = function () {
        if (xhr.readyState === 4) {
            if (xhr.status === 200) {

                document.querySelector(".feed-post").innerHTML = xhr.responseText;

                closePopup();

               
                document.querySelectorAll(".filter-tag").forEach(function (tag) {
                    tag.classList.remove("selected");
                });

             
                var filterContainer = document.querySelector(".filter");

                categories.forEach(function (cat) {
                    var tag = document.querySelector(".filter-tag[data-category='" + cat + "']");
                    if (tag) {
                        tag.classList.add("selected");
                        filterContainer.prepend(tag);
                    }
                });

             
                document.querySelectorAll("#categorySelect input").forEach(function (input) {
                    input.checked = false;
                });

                categories.forEach(function (cat) {
                    var checkbox = document.querySelector("#categorySelect input[value='" + cat + "']");
                    if (checkbox) {
                        checkbox.checked = true;
                    }
                });

            } else {
                alert("Error loading data");
            }
        }
    };

    xhr.send();
}
document.addEventListener("DOMContentLoaded", function () {

    document.getElementById("applyFilter").addEventListener("click", function () {
        var categories = [];
        document.querySelectorAll("#categorySelect input:checked").forEach(function (input) {
            categories.push(input.value);
        });
        applyFilter(categories);
    });

    document.querySelectorAll(".filter-tag").forEach(function (tag) {
        tag.addEventListener("click", function (e) {
            e.preventDefault();
            this.classList.toggle("selected");

            var categories = [];
            document.querySelectorAll(".filter-tag.selected").forEach(function (selectedTag) {
                categories.push(selectedTag.dataset.category);
            });

            applyFilter(categories);
        });
    });

});