<!-- <template>
  <div
    style="padding: 30px; background: linear-gradient(135deg, #fce4ec, #f8bbd9); min-height: 100vh"
  >
    <el-input
      v-model="search"
      placeholder="Search articles by title"
      clearable
      @input="fetchArticles"
      style="width: 300px; margin-bottom: 20px; border-radius: 20px"
    />

    <el-button
      type="primary"
      @click="openAddDialog"
      style="
        border-radius: 20px;
        margin-left: 10px;
        background-color: #ffb0c2;
        border: 2px solid #fa96ad;
      "
      >New Article</el-button
    >

    <el-table
      :data="articles"
      border
      style="width: 100%; margin-top: 20px; border-radius: 15px; overflow: hidden"
    >
      <el-table-column prop="id" label="ID" width="250" />
      <el-table-column prop="title" label="Title" />
      <el-table-column prop="body" label="Body" />
      <el-table-column label="Actions" width="180">
        <template #default="scope">
          <el-button size="small" @click="openEditDialog(scope.row)" style="border-radius: 15px"
            >Edit</el-button
          >
          <el-button
            type="danger"
            size="small"
            @click="deleteArticle(scope.row.id)"
            style="border-radius: 15px; margin-left: 5px"
            >Delete</el-button
          >
        </template>
      </el-table-column>
    </el-table>

    <el-pagination
      background
      layout="prev, pager, next"
      :page-size="pageSize"
      :current-page="page"
      :total="total"
      @current-change="handlePageChange"
      style="margin-top: 20px; text-align: center"
    />

    <el-dialog
      :title="isEditing ? 'Edit Article' : 'Add Article'"
      v-model="dialogVisible"
      style="border-radius: 20px"
    >
      <el-form :model="form">
        <el-form-item label="Title">
          <el-input v-model="form.title" style="border-radius: 15px" />
        </el-form-item>
        <el-form-item label="Body">
          <el-input type="textarea" v-model="form.body" style="border-radius: 15px" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false" style="border-radius: 15px">Cancel</el-button>
        <el-button
          type="primary"
          @click="saveArticle"
          style="border-radius: 15px; margin-left: 10px"
          >Save</el-button
        >
      </template>
    </el-dialog>
  </div>
</template>

<script>
import axios from 'axios'

export default {
  name: 'ArticleList',
  data() {
    return {
      articles: [],
      page: 1,
      pageSize: 5,
      total: 0,
      search: '',
      dialogVisible: false,
      isEditing: false,
      form: {
        id: '',
        title: '',
        body: '',
      },
    }
  },
  mounted() {
    this.fetchArticles()
  },
  methods: {
    async fetchArticles() {
      try {
        const response = await axios.get('https://localhost:7066/api/posts', {
          params: {
            page: this.page,
            pageSize: this.pageSize,
            search: this.search,
          },
        })
        this.articles = response.data.articles
        this.total = response.data.totalItems
      } catch (error) {
        console.error(error)
      }
    },
    handlePageChange(page) {
      this.page = page
      this.fetchArticles()
    },
    openAddDialog() {
      this.isEditing = false
      this.form = { title: '', body: '' }
      this.dialogVisible = true
    },
    openEditDialog(article) {
      this.isEditing = true
      this.form = { ...article }
      this.dialogVisible = true
    },
    async saveArticle() {
      try {
        if (this.isEditing) {
          await axios.put(`https://localhost:7066/api/posts/${this.form.id}`, {
            id: this.form.id,
            title: this.form.title,
            body: this.form.body,
          })
        } else {
          await axios.post('https://localhost:7066/api/posts', {
            title: this.form.title,
            body: this.form.body,
          })
        }
        this.dialogVisible = false
        this.fetchArticles()
      } catch (error) {
        console.error(error)
      }
    },
    async deleteArticle(id) {
      if (confirm('Are you sure you want to delete this article?')) {
        try {
          await axios.delete(`https://localhost:7066/api/posts/${id}`)
          this.fetchArticles()
        } catch (error) {
          console.error(error)
        }
      }
    },
  },
}
</script>

<style scoped>
:deep(.el-input__inner) {
  border-radius: 20px;
}

:deep(.el-table) {
  border-radius: 15px;
}

:deep(.el-dialog) {
  border-radius: 20px;
}

:deep(.el-button) {
  border-radius: 15px;
}

:deep(.el-textarea__inner) {
  border-radius: 15px;
}
</style> -->

<template>
  <div style="padding: 30px">
    <el-input
      v-model="search"
      placeholder="Search articles by title"
      clearable
      @input="fetchArticles"
      style="width: 300px; margin-bottom: 20px"
    />

    <el-button type="primary" @click="openAddDialog">New Article</el-button>

    <el-table :data="articles" border style="width: 100%; margin-top: 20px">
      <el-table-column prop="id" label="ID" width="250" />
      <el-table-column prop="title" label="Title" />
      <el-table-column prop="body" label="Body" />
      <el-table-column label="Actions" width="180">
        <template #default="scope">
          <el-button size="small" @click="openEditDialog(scope.row)">Edit</el-button>
          <el-button type="danger" size="small" @click="deleteArticle(scope.row.id)"
            >Delete</el-button
          >
        </template>
      </el-table-column>
    </el-table>

    <el-pagination
      background
      layout="prev, pager, next"
      :page-size="pageSize"
      :current-page="page"
      :total="total"
      @current-change="handlePageChange"
      style="margin-top: 20px"
    />

    <el-dialog :title="isEditing ? 'Edit Article' : 'Add Article'" v-model="dialogVisible">
      <el-form :model="form">
        <el-form-item label="Title">
          <el-input v-model="form.title" />
        </el-form-item>
        <el-form-item label="Body">
          <el-input type="textarea" v-model="form.body" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">Cancel</el-button>
        <el-button type="primary" @click="saveArticle">Save</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import axios from 'axios'

export default {
  name: 'ArticleList',
  data() {
    return {
      articles: [],
      page: 1,
      pageSize: 5,
      total: 0,
      search: '',
      dialogVisible: false,
      isEditing: false,
      form: {
        id: '',
        title: '',
        body: '',
      },
    }
  },
  mounted() {
    this.fetchArticles()
  },
  methods: {
    async fetchArticles() {
      try {
        const response = await axios.get('https://localhost:7066/api/posts', {
          params: {
            page: this.page,
            pageSize: this.pageSize,
            search: this.search,
          },
        })
        this.articles = response.data.articles
        this.total = response.data.totalItems
      } catch (error) {
        console.error(error)
      }
    },
    handlePageChange(page) {
      this.page = page
      this.fetchArticles()
    },
    openAddDialog() {
      this.isEditing = false
      this.form = { title: '', body: '' }
      this.dialogVisible = true
    },
    openEditDialog(article) {
      this.isEditing = true
      this.form = { ...article }
      this.dialogVisible = true
    },
    async saveArticle() {
      try {
        if (this.isEditing) {
          await axios.put(`https://localhost:7066/api/posts/${this.form.id}`, {
            id: this.form.id,
            title: this.form.title,
            body: this.form.body,
          })
        } else {
          await axios.post('https://localhost:7066/api/posts', {
            title: this.form.title,
            body: this.form.body,
          })
        }
        this.dialogVisible = false
        this.fetchArticles()
      } catch (error) {
        console.error(error)
      }
    },
    async deleteArticle(id) {
      if (confirm('Are you sure you want to delete this article?')) {
        try {
          await axios.delete(`https://localhost:7066/api/posts/${id}`)
          this.fetchArticles()
        } catch (error) {
          console.error(error)
        }
      }
    },
  },
}
</script>
