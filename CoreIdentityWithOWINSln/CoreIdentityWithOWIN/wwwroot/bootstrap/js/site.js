function AddRoute() {
    var lastRowIndex = $('#ExTable tbody tr').length;
    var flightOptions = generateFlightOptions();

    var newRow = `
    <tr>
        <td>
            <select name="TransitRouteFlights[${lastRowIndex}].FlightInfoId" class="form-control">
                <option value="">-- Select Flight --</option>
                ${flightOptions}
            </select>
        </td>
        <td><input type="text" name="TransitRouteFlights[${lastRowIndex}].DepartureCity" class="form-control" /></td>
        <td><input type="text" name="TransitRouteFlights[${lastRowIndex}].ArrivalCity" class="form-control" /></td>
        <td><input type="number" name="TransitRouteFlights[${lastRowIndex}].FlightDuration" class="form-control" /></td>
        <td><input type="number" name="TransitRouteFlights[${lastRowIndex}].RouteFare" class="form-control route-fare" oninput="calculateTotalFare()" /></td>
        <td><button onclick="DeleteItem(this)" class="btn btn-danger" type="button">Remove</button></td>
    </tr>`;

    $("#ExTable tbody").append(newRow);
}

function calculateTotalFare() {
    var total = 0;
    $(".route-fare").each(function () {
        var val = parseFloat($(this).val());
        if (!isNaN(val)) total += val;
    });
    $("#FlightFare").val(total.toFixed(2));
}

function DeleteItem(btn) {
    $(btn).closest('tr').remove();
    reCalculateIndex();
    calculateTotalFare();
}

function reCalculateIndex() {
    $("#ExTable tbody tr").each(function (index, row) {
        $(row).find("input, select").each(function () {
            var name = $(this).attr("name");
            if (name) {
                $(this).attr("name", name.replace(/\[\d+\]/, "[" + index + "]"));
            }
        });
    });
}

function CreateReservation() {
    var form = $("#createForm");

    
    if (!form.valid()) {
        return false;
    }

    var formData = new FormData(form[0]);

    $.ajax({
        url: form.attr("action"),
        type: "POST",
        data: formData,
        processData: false,
        contentType: false,
        success: function (res) {
            alert("Reservation Saved Successfully!");
            window.location.href = "/FlightReservations/Index";
        },
        error: function (err) {
            console.log(err);
            
        }
    });
}
function openSpaModal(url, title) {
    $("#modalTitle").text(title);
    $("#modalBody").html('<div class="text-center"><div class="spinner-border text-primary"></div></div>');
    $("#spaModal").modal('show');

 
    $.get(url, function (data) {
        $("#modalBody").html(data);

        
        var form = $("#modalBody").find("form");
        $.validator.unobtrusive.parse(form);
    });
}