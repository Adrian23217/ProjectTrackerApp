const apiUrl = `${window.location.origin}/api/projects`;
const messageEl = document.getElementById("message");

function showMessage(text, isError = false) {
    messageEl.textContent = text;
    messageEl.classList.toggle("error", isError);
}

async function loadProjects() {
    const response = await fetch(apiUrl);
    if (!response.ok) {
        showMessage("Не удалось загрузить проекты", true);
        return;
    }

    const projects = await response.json();
    const tbody = document.getElementById("projects");
    tbody.innerHTML = "";

    projects.forEach((item) => {
        const row = document.createElement("tr");
        row.innerHTML = `
            <td>${escapeHtml(item.title)}</td>
            <td>${escapeHtml(item.studentName)}</td>
            <td>
                <select data-id="${item.id}" class="status-select">
                    ${statusOptions(item.status)}
                </select>
            </td>
            <td>${escapeHtml(item.priority)}</td>
            <td class="actions">
                <button class="danger" data-delete="${item.id}">Удалить</button>
            </td>
        `;
        tbody.appendChild(row);
    });

    tbody.querySelectorAll("[data-delete]").forEach((button) => {
        button.addEventListener("click", () => deleteProject(button.dataset.delete));
    });

    tbody.querySelectorAll(".status-select").forEach((select) => {
        select.addEventListener("change", () => changeStatus(select.dataset.id, select.value));
    });
}

function statusOptions(current) {
    const statuses = ["New", "InProgress", "OnReview", "Done", "Cancelled"];
    return statuses
        .map((status) => `<option value="${status}" ${status === current ? "selected" : ""}>${status}</option>`)
        .join("");
}

async function createProject() {
    const request = {
        title: document.getElementById("title").value.trim(),
        studentName: document.getElementById("student").value.trim(),
        description: document.getElementById("description").value.trim(),
        priority: document.getElementById("priority").value.trim() || "Normal",
        deadline: document.getElementById("deadline").value || null
    };

    const response = await fetch(apiUrl, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(request)
    });

    if (!response.ok) {
        const errorText = await response.text();
        showMessage(errorText || "Ошибка при добавлении", true);
        return;
    }

    showMessage("Проект успешно добавлен");
    document.getElementById("title").value = "";
    document.getElementById("student").value = "";
    document.getElementById("description").value = "";
    document.getElementById("priority").value = "";
    document.getElementById("deadline").value = "";
    await loadProjects();
}

async function deleteProject(id) {
    const response = await fetch(`${apiUrl}/${id}`, { method: "DELETE" });
    if (!response.ok) {
        showMessage("Не удалось удалить проект", true);
        return;
    }

    showMessage("Проект удалён");
    await loadProjects();
}

async function changeStatus(id, status) {
    const response = await fetch(`${apiUrl}/${id}/status?status=${status}`, {
        method: "PUT"
    });

    if (!response.ok) {
        showMessage("Не удалось изменить статус", true);
        return;
    }

    showMessage("Статус обновлён");
    await loadProjects();
}

function escapeHtml(value) {
    return String(value ?? "")
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#39;");
}

document.getElementById("addBtn").addEventListener("click", createProject);
loadProjects();
