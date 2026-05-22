<script setup>
import { ref, onMounted } from "vue";
import axios from "axios";

const todos = ref([]);
const newTodo = ref("");
const editingId = ref(null);
const editingTitle = ref("");

const API = "http://localhost:5009/api/Todo";

const loadTodos = async () => {
  const response = await axios.get(API);
  todos.value = response.data;
};

const addTodo = async () => {
  if (!newTodo.value) return;

  todos.value.push({
    id: Date.now(),
    title: newTodo.value,
    isSuccess: false,
  });

  newTodo.value = "";
};

const deleteTodo = (id) => {
  todos.value = todos.value.filter((x) => x.id !== id);
};

const startEdit = (todo) => {
  editingId.value = todo.id;
  editingTitle.value = todo.title;
};

const saveEdit = (todo) => {
  todo.title = editingTitle.value;
  editingId.value = null;
};

onMounted(() => {
  loadTodos();
});
</script>

<template>
  <div class="app">
    <div class="container">
      <div class="header">
        <h1>Todo Management</h1>

        <div class="add-box">
          <input
            v-model="newTodo"
            placeholder="Nhập công việc..."
          />

          <button @click="addTodo">
            Thêm
          </button>
        </div>
      </div>

      <table>
        <thead>
          <tr>
            <th>ID</th>
            <th>Công việc</th>
            <th>Trạng thái</th>
            <th class="action-column">Hành động</th>
          </tr>
        </thead>

        <tbody>
          <tr v-for="todo in todos" :key="todo.id">
            <td>{{ todo.id }}</td>

            <td>
              <div v-if="editingId !== todo.id">
                {{ todo.title }}
              </div>

              <div v-else>
                <input
                  class="edit-input"
                  v-model="editingTitle"
                />
              </div>
            </td>

            <td>
              <span
                class="status"
                :class="todo.isSuccess ? 'done' : 'pending'"
              >
                {{ todo.isSuccess ? "Done" : "Pending" }}
              </span>
            </td>

            <td>
              <div class="actions">
                <button
                  v-if="editingId !== todo.id"
                  class="edit"
                  @click="startEdit(todo)"
                >
                  Sửa
                </button>

                <button
                  v-else
                  class="save"
                  @click="saveEdit(todo)"
                >
                  Lưu
                </button>

                <button
                  class="delete"
                  @click="deleteTodo(todo.id)"
                >
                  Xóa
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<style>
* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}

body {
  background: #f1f5f9;
  font-family: Arial, Helvetica, sans-serif;
}

.app {
  padding: 40px 20px;
}

.container {
  max-width: 1000px;
  margin: auto;
  background: white;
  padding: 30px;
  border-radius: 18px;
  box-shadow: 0 4px 20px rgba(0,0,0,0.08);
}

.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 30px;
}

h1 {
  color: #111827;
}

.add-box {
  display: flex;
  gap: 10px;
}

.add-box input {
  width: 260px;
  padding: 12px;
  border-radius: 10px;
  border: 1px solid #d1d5db;
  outline: none;
}

.add-box button {
  background: #2563eb;
  color: white;
  border: none;
  padding: 12px 18px;
  border-radius: 10px;
  cursor: pointer;
  font-weight: bold;
}

table {
  width: 100%;
  border-collapse: collapse;
}

thead {
  background: #2563eb;
  color: white;
}

th,
td {
  padding: 16px;
  text-align: left;
}

tbody tr {
  border-bottom: 1px solid #e5e7eb;
  transition: 0.2s;
}

tbody tr:hover {
  background: #f9fafb;
}

.status {
  padding: 6px 14px;
  border-radius: 999px;
  color: white;
  font-size: 13px;
  font-weight: bold;
}

.done {
  background: #22c55e;
}

.pending {
  background: #f59e0b;
}

.actions {
  display: flex;
  gap: 10px;
}

.actions button {
  border: none;
  padding: 8px 14px;
  border-radius: 8px;
  cursor: pointer;
  color: white;
  font-weight: bold;
}

.edit {
  background: #f59e0b;
}

.save {
  background: #16a34a;
}

.delete {
  background: #dc2626;
}

.edit-input {
  width: 100%;
  padding: 10px;
  border-radius: 8px;
  border: 1px solid #d1d5db;
}

.action-column {
  width: 220px;
}
</style>