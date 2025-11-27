package com.example.namnd_se183115_se1711.adapter;

import static java.security.AccessController.getContext;

import android.content.Context;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;

import com.example.namnd_se183115_se1711.R;
import com.example.namnd_se183115_se1711.model.Author;

import java.util.ArrayList;

public class AuthorAdapter extends ArrayAdapter<Author> {
    public AuthorAdapter(@NonNull Context context, ArrayList<Author> list) {
        super(context, 0, list);
    }

    @NonNull
    @Override
    public View getView(int position, @Nullable View convertView, @NonNull ViewGroup parent) {

        if (convertView == null) {
            convertView = LayoutInflater.from(getContext()).inflate(R.layout.author_item, parent, false);
        }

        Author item = getItem(position);

        TextView tvId = convertView.findViewById(R.id.tvId);
        TextView tvName = convertView.findViewById(R.id.tvName);
        TextView tvEmail = convertView.findViewById(R.id.tvEmail);
        TextView tvPhone = convertView.findViewById(R.id.tvPhone);
        TextView tvAddress = convertView.findViewById(R.id.tvAddress);

        assert item != null;
        tvId.setText(item.getId());
        tvName.setText(item.getName());
        tvEmail.setText(item.getEmail());
        tvPhone.setText(item.getPhone());
        tvAddress.setText(item.getAddress());


        return convertView;
    }
}
