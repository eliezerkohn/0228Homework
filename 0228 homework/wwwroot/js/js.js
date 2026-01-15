$(() => {
    let rowIndex = 0;

    $("#add-rows").on("click", function () {
        rowIndex++;

        $("#rows-container").append(`
            <div class="row g-3 mt-2">
                <div class="col-md-4">
                    <input
                        class="form-control"
                        type="text"
                        name="people[${rowIndex}].firstname"
                        placeholder="Enter first name"
                    />
                </div>

                <div class="col-md-4">
                    <input
                        class="form-control"
                        type="text"
                        name="people[${rowIndex}].lastname"
                        placeholder="Enter last name"
                    />
                </div>

                <div class="col-md-4">
                    <input
                        class="form-control"
                        type="number"
                        name="people[${rowIndex}].age"
                        placeholder="Enter age"
                    />
                </div>
            </div>
        `);
    });
});
