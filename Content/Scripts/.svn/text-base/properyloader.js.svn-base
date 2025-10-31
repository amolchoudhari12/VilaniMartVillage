function LoadOtherProperties(pageNumber) {

    $("#divpager").html("<span> Loading result.... </span><img src='../../Content/Icons/ajax-loader.gif'>");
    var index = parseInt(pageNumber) + 1;
    var resultArea = "ResultPage" + index;

    $.ajax({
        type: 'POST',
        dataType: 'html',
        url: '/Home/PropertyResults',
        // you can use an object here
        data: { 'id': pageNumber },
        success: function (data) {

            $("#" + resultArea + "").html(data);
            $("#loadingImage").html("");
        }
    });
}
function SearchPropertyResult() {
    
    var localAreaId = $("#LocalArea option:selected").val();
    if (localAreaId.length <= 0) {
        localAreaId = -1;
        window.location.reload();
    }
    else {
        $("#ResultPage").html("");
        $("#loadingImage").html("<img src='../../Content/Icons/ajax-loader.gif'>");

        $.ajax({
            type: 'GET',
            dataType: 'html',
            url: '/Home/SearchPropertyResult',
            data: { 'id': localAreaId },
            success: function (data) {

                $("#ResultPage").html(data);
                $("#loadingImage").html("");
            }
        });
    }
}