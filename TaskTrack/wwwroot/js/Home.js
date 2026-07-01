var j = jQuery.noConflict();

j(document).ready(function () {
    GetAdminStatsData();
});

function GetAdminStatsData() {
    j.ajax({
        url: "/Home/GetAdminStatsData",
        type: "POST",
        success: function (response) {
            if (response.isSuccess) {
                var result = response.data.result;
                j(".completedTaskCount").text(result.completedTaskCount);
                j(".pendingTaskCount").text(result.pendingTaskCount);
                j(".totalNoOfTask").text(result.totalNoOfTask);
                j(".totalNoOfUsers").text(result.totalNoOfUsers);
            } else {
                Swal.fire({
                    icon: 'error',
                    title: 'Oops...',
                    text: 'Failed to get admin stats data.',
                    confirmButtonColor: '#d33'
                });
            }
        },
        error: function () {
            Swal.fire({
                icon: 'error',
                title: 'Oops...',
                text: 'An error occurred.',
                confirmButtonColor: '#d33'
            });
        }
    });
}