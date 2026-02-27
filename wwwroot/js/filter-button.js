$(".filter").on("wheel", function (e) {

    e.preventDefault();

    this.scrollBy({
        left: e.originalEvent.deltaY * 1.2,
        behavior: "smooth"
    });

});

