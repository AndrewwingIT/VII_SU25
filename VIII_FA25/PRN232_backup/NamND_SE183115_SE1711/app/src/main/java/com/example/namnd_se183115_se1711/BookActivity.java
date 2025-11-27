package com.example.namnd_se183115_se1711;

import android.content.Intent;
import android.os.Bundle;
import android.util.Log;
import android.widget.Button;
import android.widget.ListView;
import android.widget.Toast;

import androidx.activity.EdgeToEdge;
import androidx.appcompat.app.AppCompatActivity;

import com.example.namnd_se183115_se1711.adapter.BookAdapter;
import com.example.namnd_se183115_se1711.di.NetworkModule;
import com.example.namnd_se183115_se1711.model.Book;
import com.example.namnd_se183115_se1711.remote.BookAPI;

import java.util.ArrayList;
import java.util.List;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class BookActivity extends AppCompatActivity {

    private ArrayList<Book> list = new ArrayList<>();
    private BookAdapter adapter;
    private String idBook;
    private Boolean isDelete = false;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        EdgeToEdge.enable(this);
        setContentView(R.layout.activity_book);

        Button btnBack = findViewById(R.id.btnBack);
        btnBack.setOnClickListener(v -> {
            finish();
        });

        ListView listView = findViewById(R.id.lvBook);
        adapter = new BookAdapter(this, list);
        listView.setAdapter(adapter);

        fetchData();

        Button btnAdd = findViewById(R.id.btnAdd);
        btnAdd.setOnClickListener(v -> {
            Intent intent = new Intent(BookActivity.this, CreateEditBookActivity.class);
            startActivity(intent);
        });

        Button btnReload = findViewById(R.id.btnReload);
        btnReload.setOnClickListener(v -> {
            fetchData();
        });

        Button btnUpdate = findViewById(R.id.btnUpdate);
        Button btnDelete = findViewById(R.id.btnDelete);

        btnUpdate.setEnabled(false);
        btnUpdate.setOnClickListener(v -> {
            Intent intent = new Intent(BookActivity.this, CreateEditBookActivity.class);
            intent.putExtra("book_id", idBook);
            startActivity(intent);

            btnUpdate.setEnabled(false);
            btnDelete.setEnabled(false);
        });

        btnDelete.setEnabled(false);
        btnDelete.setOnClickListener(v -> {
            if (!isDelete) {
                Toast.makeText(BookActivity.this, "Press again to delete", Toast.LENGTH_SHORT).show();
                isDelete = true;
                return;
            }

            isDelete = false;
            delete(idBook);

            btnUpdate.setEnabled(false);
            btnDelete.setEnabled(false);
        });

        listView.setOnItemClickListener((parent, view, position, id) -> {
            Book selected = list.get(position);
            idBook = selected.getBook_id();
            btnUpdate.setEnabled(true);
            btnDelete.setEnabled(true);
        });

    }

    private void delete(String id) {
        BookAPI api = NetworkModule.getBookAPI();

        Call<Book> call = api.deleteBook(Integer.parseInt(id));
        call.enqueue(new Callback<Book>() {
            @Override
            public void onResponse(Call<Book> call, Response<Book> response) {
                if (response.isSuccessful()) {
                    Toast.makeText(BookActivity.this, "Book deleted successfully", Toast.LENGTH_SHORT).show();
                    fetchData();
                } else {
                    Log.e("API Error", "Response not successful: " + response.code());
                    Toast.makeText(BookActivity.this, "Error: " + response.code(), Toast.LENGTH_SHORT).show();
                }
            }

            @Override
            public void onFailure(Call<Book> call, Throwable t) {
                Log.e("API Error", "Network request failed: " + t.getMessage());
                Toast.makeText(BookActivity.this, "Network error: " + t.getMessage(), Toast.LENGTH_SHORT).show();
            }
        });
    }

    private void fetchData() {
        BookAPI api = NetworkModule.getBookAPI();

        Call<List<Book>> call = api.getAllBook();

        call.enqueue(new Callback<List<Book>>() {
            @Override
            public void onResponse(Call<List<Book>> call, Response<List<Book>> response) {
                if (!response.isSuccessful() || response.body() == null) {
                    Toast.makeText(BookActivity.this, "Error: " + response.code(), Toast.LENGTH_SHORT).show();
                    return;
                }

                list.clear();
                list.addAll(response.body());

                adapter.notifyDataSetChanged();
                Toast.makeText(BookActivity.this, "Data fetched", Toast.LENGTH_SHORT).show();
            }

            @Override
            public void onFailure(Call<List<Book>> call, Throwable t) {
                Toast.makeText(BookActivity.this, "Network error: " + t.getMessage(), Toast.LENGTH_SHORT).show();
            }
        });
    }
}
