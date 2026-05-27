<script setup>
import { computed, onMounted, reactive, ref } from 'vue'
import axios from 'axios'

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:63216'

const accounts = ref([])
const transactions = ref([])
const fraudLogs = ref([])
const loading = ref(false)
const message = ref('')
const error = ref('')

const createForm = reactive({
  id: '',
  owner: ''
})

const depositForm = reactive({
  id: '',
  amount: 0
})

const withdrawForm = reactive({
  id: '',
  amount: 0
})

const transferForm = reactive({
  fromAccountId: '',
  toAccountId: '',
  amount: 0
})

const totalBalance = computed(() => {
  return accounts.value.reduce((sum, account) => sum + Number(account.balance || 0), 0)
})

const totalDeposited = computed(() => {
  return transactions.value
    .filter(t => t.type === 'DEPOSIT')
    .reduce((sum, t) => sum + Number(t.amount || 0), 0)
})

const totalWithdrawn = computed(() => {
  return transactions.value
    .filter(t => t.type === 'WITHDRAW')
    .reduce((sum, t) => sum + Number(t.amount || 0), 0)
})

function setSuccess(text) {
  message.value = text
  error.value = ''
}

function setError(err) {
  message.value = ''
  error.value = err?.response?.data?.message || err?.message || 'Có lỗi xảy ra'
}

async function loadAccounts() {
  const response = await axios.get(`${API_BASE_URL}/api/Accounts`)
  accounts.value = response.data
}

async function loadTransactions() {
  const response = await axios.get(`${API_BASE_URL}/api/Transactions`)
  transactions.value = response.data
}

async function loadFraudLogs() {
  const response = await axios.get(`${API_BASE_URL}/api/FraudLogs`)
  fraudLogs.value = response.data
}

async function reloadAll() {
  loading.value = true

  try {
    await Promise.all([
      loadAccounts(),
      loadTransactions(),
      loadFraudLogs()
    ])
  } catch (err) {
    console.error(err)
    setError(err)
  } finally {
    loading.value = false
  }
}

async function createAccount() {
  if (!createForm.id.trim()) {
    setError('Vui lòng nhập mã tài khoản')
    return
  }

  if (!createForm.owner.trim()) {
    setError('Vui lòng nhập tên chủ tài khoản')
    return
  }

  loading.value = true

  try {
    await axios.post(`${API_BASE_URL}/api/Accounts/create`, {
      id: createForm.id.trim(),
      owner: createForm.owner.trim()
    })

    setSuccess('Tạo tài khoản thành công')

    createForm.id = ''
    createForm.owner = ''

    await reloadAll()
  } catch (err) {
    console.error(err)
    setError(err)
  } finally {
    loading.value = false
  }
}

async function depositMoney() {
  if (!depositForm.id.trim()) {
    setError('Vui lòng nhập tài khoản nhận tiền')
    return
  }

  if (Number(depositForm.amount) <= 0) {
    setError('Số tiền nạp phải lớn hơn 0')
    return
  }

  loading.value = true

  try {
    await axios.post(`${API_BASE_URL}/api/Accounts/deposit`, {
      id: depositForm.id.trim(),
      amount: Number(depositForm.amount)
    })

    setSuccess('Nạp tiền thành công')

    depositForm.amount = 0

    await reloadAll()
  } catch (err) {
    console.error(err)
    setError(err)
  } finally {
    loading.value = false
  }
}

async function withdrawMoney() {
  if (!withdrawForm.id.trim()) {
    setError('Vui lòng nhập tài khoản rút tiền')
    return
  }

  if (Number(withdrawForm.amount) <= 0) {
    setError('Số tiền rút phải lớn hơn 0')
    return
  }

  loading.value = true

  try {
    await axios.post(`${API_BASE_URL}/api/Accounts/withdraw`, {
      id: withdrawForm.id.trim(),
      amount: Number(withdrawForm.amount)
    })

    setSuccess('Rút tiền thành công')

    withdrawForm.amount = 0

    await reloadAll()
  } catch (err) {
    console.error(err)
    setError(err)
  } finally {
    loading.value = false
  }
}

async function transferMoney() {
  if (!transferForm.fromAccountId.trim()) {
    setError('Vui lòng nhập tài khoản chuyển')
    return
  }

  if (!transferForm.toAccountId.trim()) {
    setError('Vui lòng nhập tài khoản nhận')
    return
  }

  if (transferForm.fromAccountId.trim() === transferForm.toAccountId.trim()) {
    setError('Không thể chuyển tiền cho cùng một tài khoản')
    return
  }

  if (Number(transferForm.amount) <= 0) {
    setError('Số tiền chuyển phải lớn hơn 0')
    return
  }

  loading.value = true

  try {
    await axios.post(`${API_BASE_URL}/api/Accounts/transfer`, {
      fromAccountId: transferForm.fromAccountId.trim(),
      toAccountId: transferForm.toAccountId.trim(),
      amount: Number(transferForm.amount)
    })

    setSuccess('Chuyển tiền thành công')

    transferForm.amount = 0

    await reloadAll()
  } catch (err) {
    console.error(err)
    setError(err)
  } finally {
    loading.value = false
  }
}

function formatMoney(value) {
  return new Intl.NumberFormat('vi-VN').format(value || 0) + ' VNĐ'
}

function formatDate(value) {
  if (!value) return '-'
  return new Date(value).toLocaleString('vi-VN')
}

function transactionClass(type) {
  if (type === 'DEPOSIT') return 'badge badge-green'
  if (type === 'WITHDRAW') return 'badge badge-red'
  if (type === 'TRANSFER') return 'badge badge-blue'
  if (type === 'CREATE') return 'badge badge-gray'
  return 'badge'
}

onMounted(() => {
  reloadAll()
})
</script>

<template>
  <div class="layout">
    <aside class="sidebar">
      <div class="brand">
        <div class="brand-icon">B</div>
        <div>
          <h2>Bank EDA</h2>
          <p>Core Banking Demo</p>
        </div>
      </div>

      <nav class="nav">
        <a class="nav-item active">Dashboard</a>
        <a class="nav-item">Accounts</a>
        <a class="nav-item">Transactions</a>
        <a class="nav-item">Fraud Detection</a>
      </nav>

      <div class="system-box">
        <span class="status-dot"></span>
        <div>
          <strong>System Online</strong>
          <p>API: {{ API_BASE_URL }}</p>
        </div>
      </div>
    </aside>

    <main class="main">
      <header class="topbar">
        <div>
          <p class="eyebrow">Event Driven Architecture</p>
          <h1>Banking Operations Dashboard</h1>
          <p class="subtitle">
            Quản lý tài khoản, giao dịch, chuyển tiền và phát hiện rút tiền bất thường.
          </p>
        </div>

        <button class="primary-btn" @click="reloadAll" :disabled="loading">
          {{ loading ? 'Đang tải...' : 'Tải lại dữ liệu' }}
        </button>
      </header>

      <section v-if="message" class="alert alert-success">
        {{ message }}
      </section>

      <section v-if="error" class="alert alert-error">
        {{ error }}
      </section>

      <section class="stats-grid">
        <div class="stat-card">
          <span class="stat-label">Tổng tài khoản</span>
          <strong>{{ accounts.length }}</strong>
          <p>Đang hoạt động trong hệ thống</p>
        </div>

        <div class="stat-card">
          <span class="stat-label">Tổng số dư</span>
          <strong>{{ formatMoney(totalBalance) }}</strong>
          <p>Số tiền hiện có trong các tài khoản</p>
        </div>

        <div class="stat-card">
          <span class="stat-label">Tổng giao dịch</span>
          <strong>{{ transactions.length }}</strong>
          <p>Ghi nhận trong SQL Server</p>
        </div>

        <div class="stat-card danger-stat">
          <span class="stat-label">Cảnh báo gian lận</span>
          <strong>{{ fraudLogs.length }}</strong>
          <p>Rút tiền lớn hơn 1.000.000 VNĐ</p>
        </div>
      </section>

      <section class="operation-grid">
        <div class="panel">
          <div class="panel-header">
            <h2>Mở tài khoản mới</h2>
            <p>Tạo hồ sơ tài khoản ngân hàng cho khách hàng.</p>
          </div>

          <div class="form-group">
            <label>Mã tài khoản</label>
            <input v-model="createForm.id" placeholder="VD: TK1" />
          </div>

          <div class="form-group">
            <label>Chủ tài khoản</label>
            <input v-model="createForm.owner" placeholder="VD: Nguyễn Văn A" />
          </div>

          <button class="primary-btn full" @click="createAccount">
            Tạo tài khoản
          </button>
        </div>

        <div class="panel">
          <div class="panel-header">
            <h2>Nạp tiền</h2>
            <p>Ghi nhận giao dịch nạp tiền vào tài khoản.</p>
          </div>

          <div class="form-group">
            <label>Tài khoản nhận</label>
            <input v-model="depositForm.id" placeholder="VD: TK1" />
          </div>

          <div class="form-group">
            <label>Số tiền</label>
            <input v-model="depositForm.amount" type="number" />
          </div>

          <button class="success-btn full" @click="depositMoney" :disabled="loading">
            Nạp tiền
          </button>
        </div>

        <div class="panel">
          <div class="panel-header">
            <h2>Rút tiền</h2>
            <p>Rút tiền và kích hoạt FraudDetectionService nếu vượt ngưỡng.</p>
          </div>

          <div class="form-group">
            <label>Tài khoản rút</label>
            <input v-model="withdrawForm.id" placeholder="VD: TK1" />
          </div>

          <div class="form-group">
            <label>Số tiền</label>
            <input v-model="withdrawForm.amount" type="number" />
          </div>

          <div class="warning-note">
            Giao dịch rút tiền trên 1.000.000 VNĐ sẽ được đánh dấu bất thường.
          </div>

          <button class="danger-btn full" @click="withdrawMoney" :disabled="loading">
            Rút tiền
          </button>
        </div>

        <div class="panel">
          <div class="panel-header">
            <h2>Chuyển khoản nội bộ</h2>
            <p>Chuyển tiền từ tài khoản A sang tài khoản B.</p>
          </div>

          <div class="form-row">
            <div class="form-group">
              <label>Từ tài khoản</label>
              <input v-model="transferForm.fromAccountId" placeholder="VD: TK1" />
            </div>

            <div class="form-group">
              <label>Đến tài khoản</label>
              <input v-model="transferForm.toAccountId" placeholder="VD: TK2" />
            </div>
          </div>

          <div class="form-group">
            <label>Số tiền</label>
            <input v-model="transferForm.amount" type="number" />
          </div>

          <button class="primary-btn full" @click="transferMoney" :disabled="loading">
            Chuyển tiền
          </button>
        </div>
      </section>

      <section class="content-grid">
        <div class="table-panel large">
          <div class="table-header">
            <div>
              <h2>Danh sách tài khoản</h2>
              <p>Thông tin tài khoản và số dư hiện tại.</p>
            </div>
          </div>

          <div class="table-wrapper">
            <table>
              <thead>
                <tr>
                  <th>Mã tài khoản</th>
                  <th>Chủ tài khoản</th>
                  <th>Số dư</th>
                  <th>Ngày tạo</th>
                </tr>
              </thead>

              <tbody>
                <tr v-for="account in accounts" :key="account.id">
                  <td>
                    <strong>{{ account.id }}</strong>
                  </td>
                  <td>{{ account.owner }}</td>
                  <td class="money">{{ formatMoney(account.balance) }}</td>
                  <td>{{ formatDate(account.createdAt) }}</td>
                </tr>

                <tr v-if="accounts.length === 0">
                  <td colspan="4" class="empty">Chưa có tài khoản</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <div class="fraud-panel">
          <div class="table-header">
            <div>
              <h2>Cảnh báo rủi ro</h2>
              <p>Phát hiện giao dịch rút tiền bất thường.</p>
            </div>
          </div>

          <div v-if="fraudLogs.length === 0" class="safe-box">
            <div class="safe-icon">✓</div>
            <strong>Chưa có cảnh báo</strong>
            <p>Hệ thống chưa ghi nhận giao dịch bất thường.</p>
          </div>

          <div v-else class="fraud-list">
            <div v-for="fraud in fraudLogs" :key="fraud.id" class="fraud-item">
              <div class="fraud-top">
                <strong>{{ fraud.accountId }}</strong>
                <span>{{ formatMoney(fraud.amount) }}</span>
              </div>
              <p>{{ fraud.message }}</p>
              <small>{{ formatDate(fraud.createdAt) }}</small>
            </div>
          </div>
        </div>
      </section>

      <section class="table-panel">
        <div class="table-header">
          <div>
            <h2>Lịch sử giao dịch</h2>
            <p>Theo dõi luồng sự kiện: CREATE, DEPOSIT, WITHDRAW, TRANSFER.</p>
          </div>

          <div class="summary-mini">
            <span>Nạp: {{ formatMoney(totalDeposited) }}</span>
            <span>Rút: {{ formatMoney(totalWithdrawn) }}</span>
          </div>
        </div>

        <div class="table-wrapper">
          <table>
            <thead>
              <tr>
                <th>ID</th>
                <th>Loại</th>
                <th>Từ tài khoản</th>
                <th>Đến tài khoản</th>
                <th>Số tiền</th>
                <th>Thời gian</th>
              </tr>
            </thead>

            <tbody>
              <tr v-for="transaction in transactions" :key="transaction.id">
                <td>#{{ transaction.id }}</td>
                <td>
                  <span :class="transactionClass(transaction.type)">
                    {{ transaction.type }}
                  </span>
                </td>
                <td>{{ transaction.fromAccountId || '-' }}</td>
                <td>{{ transaction.toAccountId || '-' }}</td>
                <td class="money">{{ formatMoney(transaction.amount) }}</td>
                <td>{{ formatDate(transaction.createdAt) }}</td>
              </tr>

              <tr v-if="transactions.length === 0">
                <td colspan="6" class="empty">Chưa có giao dịch</td>
              </tr>
            </tbody>
          </table>
        </div>
      </section>
    </main>
  </div>
</template>