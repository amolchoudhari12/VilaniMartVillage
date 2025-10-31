var _gaq = _gaq || [];
_gaq.push(['_setAccount', 'UA-39464321-1']);
_gaq.push(['_trackPageview']);

(function () {
    var ga = document.createElement('script'); ga.type = 'text/javascript'; ga.async = true;
    ga.src = ('https:' == document.location.protocol ? 'https://ssl' : 'http://www') + '.google-analytics.com/ga.js';
    var s = document.getElementsByTagName('script')[0]; s.parentNode.insertBefore(ga, s);
})();

$(document).ajaxStart(function () {
    ShowSpinner();
});
$(document).ajaxStop(function () {
    HideSpinner();
});
function HideSpinner() {
    $.unblockUI();
}
function ShowSpinner() {

    $.blockUI(
        {
            message: $("#divSpinner"),
            css: { top: '35%', left: '45%', width: '300px', height: '150px' },
            centerY: true,
            centerX: true,
            ignoreIfBlocked: false
        });
}
