/*
 * Done by: Brandon Neo
 */
package data_visualisation;

import java.io.IOException;

import org.apache.hadoop.io.LongWritable;
import org.apache.hadoop.io.Text;
import org.apache.hadoop.mapreduce.Mapper;

public class ValidMapper extends Mapper<LongWritable, Text, LongWritable, Text> {
    @Override
    protected void map(LongWritable key, Text value, Mapper<LongWritable, Text, LongWritable, Text>.Context context) throws IOException, InterruptedException {
        
    	if (isValid(value.toString())) {
            context.write(key, value);
           // System.out.println("here to valid "+ key +" here value "+value);
        }
    }
    private boolean isValid(String line) {
        String[] parts = line.split(",");
        if (parts.length == 14) {
            return true;
        } else {
            return false;
        }
    }
}
