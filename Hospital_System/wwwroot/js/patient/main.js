(function ($) {
    "use strict";
    
    // Dropdown on mouse hover
    $(document).ready(function () {
        function toggleNavbarMethod() {
            if ($(window).width() > 992) {
                $('.navbar .dropdown').on('mouseover', function () {
                    $('.dropdown-toggle', this).trigger('click');
                }).on('mouseout', function () {
                    $('.dropdown-toggle', this).trigger('click').blur();
                });
            } else {
                $('.navbar .dropdown').off('mouseover').off('mouseout');
            }
        }
        toggleNavbarMethod();
        $(window).resize(toggleNavbarMethod);
    });

// Date Picker
$("#date").datetimepicker({
    format: "L",
    minDate: moment().startOf("day"),   
    daysOfWeekDisabled: [5, 6],        
});

// Time Picker
$("#time").datetimepicker({
    format: "LT",
    enabledHours: [9, 10, 11, 12, 13, 14, 15, 16],   
    stepping: 30,                                      
    minTime: moment().hours(9).minutes(0),
    maxTime: moment().hours(17).minutes(0),
});
    
    // Back to top button
    $(window).scroll(function () {
        if ($(this).scrollTop() > 100) {
            $('.back-to-top').fadeIn('slow');
        } else {
            $('.back-to-top').fadeOut('slow');
        }
    });
    $('.back-to-top').click(function () {
        $('html, body').animate({scrollTop: 0}, 1500, 'easeInOutExpo');
        return false;
    });


    // Team carousel
$(".team-carousel").owlCarousel({
    loop: true,
    margin: 30,
    nav: true,
    items: 2,        
    navText: [
        '<i class="fas fa-arrow-left"></i>',
        '<i class="fas fa-arrow-right"></i>'
    ],
    responsive: {
        0:   { items: 1 },
        768: { items: 2 }   
    }
});


    // Testimonials carousel
    $(".testimonial-carousel").owlCarousel({
        autoplay: true,
        smartSpeed: 1000,
        items: 1,
        dots: true,
        loop: true,
    });
    
})(jQuery);

