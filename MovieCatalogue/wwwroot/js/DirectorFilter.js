async function loadDirectors() {

    // 1. Вземаме стойностите от полетата

    let search = document.getElementById("search").value;

    let nationality = document.getElementById("nationality").value;

    let sortOrder = document.getElementById("sortOrder").value;

    // 2. Подготвяме адреса на заявката

    let params = new URLSearchParams({

        search: search,

        nationality: nationality,

        sortOrder: sortOrder

    });

    // 3. Изпращаме заявката към контролера

    let response = await fetch(

        "/Directors/GetFilteredDirectors?" + params

    );

    // 4. Преобразуваме JSON отговора в JavaScript обекти

    let directors = await response.json();

    // 5. Изчистваме старите редове от таблицата

    let tbody = document.getElementById("directorsTable");

    tbody.innerHTML = "";

    // 6. Добавяме ред за всеки намерен лекар

    directors.forEach(function (director) {

        let row = document.createElement("tr");

        [
            director.firstName,
            director.lastName,
            director.nationality,
            director.birthDate,
            director.moviesCount
        ].forEach(function (value) {

            let cell = document.createElement("td");
            cell.textContent = value ?? "";
            row.appendChild(cell);

        });

        // Колона с линкове за действия

        let actions = document.createElement("td");

        ["Edit", "Details", "Delete"].forEach(function (action, index) {

            if (index > 0) {

                actions.appendChild(document.createTextNode(" | "));

            }

            let link = document.createElement("a");

            link.href = "/Directors/" + action + "/" + director.id;

            link.textContent = action;

            actions.appendChild(link);

        });

        row.appendChild(actions);

        tbody.appendChild(row);

    });

}

// Автоматично филтриране

document.getElementById("search")

    .addEventListener("input", loadDirectors);

document.getElementById("nationality")

    .addEventListener("input", loadDirectors);

document.getElementById("sortOrder")

    .addEventListener("change", loadDirectors);

// Изчистване на филтрите

document.getElementById("clearFilters")

    .addEventListener("click", function () {

        document.getElementById("search").value = "";

        document.getElementById("nationality").value = "";

        document.getElementById("sortOrder").value = "name_asc";

        loadDirectors();

    });
