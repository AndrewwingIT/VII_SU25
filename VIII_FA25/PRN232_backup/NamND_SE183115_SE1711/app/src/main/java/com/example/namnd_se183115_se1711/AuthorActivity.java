package com.example.namnd_se183115_se1711;

import android.content.Intent;
import android.os.Bundle;
import android.util.Log;
import android.widget.Button;
import android.widget.ListView;
import android.widget.Toast;
import androidx.activity.EdgeToEdge;
import androidx.appcompat.app.AppCompatActivity;
import com.example.namnd_se183115_se1711.adapter.AuthorAdapter;
import com.example.namnd_se183115_se1711.di.NetworkModule;
import com.example.namnd_se183115_se1711.model.Author;
import com.example.namnd_se183115_se1711.remote.AuthorAPI;
import java.util.ArrayList;
import java.util.List;
import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class AuthorActivity extends AppCompatActivity {

    private ArrayList<Author> list = new ArrayList<>();
    private AuthorAdapter adapter;
    private String idAuthor;
    private boolean isDelete = false;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        EdgeToEdge.enable(this);
        setContentView(R.layout.activity_author);

        Button btnBack = findViewById(R.id.btnBack);
        btnBack.setOnClickListener(v -> finish());

        ListView listView = findViewById(R.id.lvAuthor);
        adapter = new AuthorAdapter(this, list);
        listView.setAdapter(adapter);

        fetchData();

        Button btnAdd = findViewById(R.id.btnAdd);
        btnAdd.setOnClickListener(v -> startActivity(new Intent(this, CreateEditAuthorActivity.class)));

        Button btnReload = findViewById(R.id.btnReload);
        btnReload.setOnClickListener(v -> fetchData());

        Button btnUpdate = findViewById(R.id.btnUpdate);
        Button btnDelete = findViewById(R.id.btnDelete);

        btnUpdate.setEnabled(false);
        btnDelete.setEnabled(false);

        btnUpdate.setOnClickListener(v -> {
            Intent intent = new Intent(this, CreateEditAuthorActivity.class);
            intent.putExtra("author_id", idAuthor);
            startActivity(intent);
            btnUpdate.setEnabled(false);
            btnDelete.setEnabled(false);
        });

        btnDelete.setOnClickListener(v -> {
            if (idAuthor == null) {
                Toast.makeText(this, "No author selected", Toast.LENGTH_SHORT).show();
                return;
            }
            if (!isDelete) {
                Toast.makeText(this, "Press again to delete", Toast.LENGTH_SHORT).show();
                isDelete = true;
                return;
            }
            isDelete = false;
            delete(idAuthor);
            btnUpdate.setEnabled(false);
            btnDelete.setEnabled(false);
        });

        listView.setOnItemClickListener((parent, view, position, id) -> {
            Author selected = list.get(position);
            idAuthor = selected.getId();
            btnUpdate.setEnabled(idAuthor != null);
            btnDelete.setEnabled(idAuthor != null);
            isDelete = false;
        });
    }

    private void delete(String id) {
        AuthorAPI api = NetworkModule.getAuthorAPI();
        Call<Author> call = api.deleteAuthor(id);
        call.enqueue(new Callback<Author>() {
            @Override
            public void onResponse(Call<Author> call, Response<Author> response) {
                if (response.isSuccessful()) {
                    Toast.makeText(AuthorActivity.this, "Author deleted successfully", Toast.LENGTH_SHORT).show();
                    fetchData();
                } else {
                    Log.e("API Error", "Response not successful: " + response.code());
                    Toast.makeText(AuthorActivity.this, "Error: " + response.code(), Toast.LENGTH_SHORT).show();
                }
            }
            @Override
            public void onFailure(Call<Author> call, Throwable t) {
                Log.e("API Error", "Network request failed: " + t.getMessage());
                Toast.makeText(AuthorActivity.this, "Network error: " + t.getMessage(), Toast.LENGTH_SHORT).show();
            }
        });
    }

    private void fetchData() {
        AuthorAPI api = NetworkModule.getAuthorAPI();
        api.getAllAuthor().enqueue(new Callback<List<Author>>() {
            @Override
            public void onResponse(Call<List<Author>> call, Response<List<Author>> response) {
                if (!response.isSuccessful() || response.body() == null) {
                    Toast.makeText(AuthorActivity.this, "Error: " + response.code(), Toast.LENGTH_SHORT).show();
                    return;
                }
                list.clear();
                list.addAll(response.body());
                adapter.notifyDataSetChanged();
                Toast.makeText(AuthorActivity.this, "Data fetched", Toast.LENGTH_SHORT).show();
            }
            @Override
            public void onFailure(Call<List<Author>> call, Throwable t) {
                Toast.makeText(AuthorActivity.this, "Network error: " + t.getMessage(), Toast.LENGTH_SHORT).show();
            }
        });
    }
}
